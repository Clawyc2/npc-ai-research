#!/usr/bin/env python3
"""
build_decisions_catalog.py — Extrae el catálogo COMPLETO de decisiones de
WorldBox 0.51.2 desde el C# puro decompilado con ILSpy
(csharp-0.51.2/DecisionsLibrary.cs, 127 decisiones) y lo cruza con:

  - BehaviourTaskActorLibrary.cs  → task objetivo y sus Beh* atómicas
  - ActorJobLibrary.cs            → jobs (rol) → lista de tasks

Salida:
  - scripts/decisions_catalog.json  (machine-readable, con línea de evidencia)
  - docs/NPC_DECISIONS_CATALOG.md   (tabla humana generada del mismo JSON)

Uso:  python3 build_decisions_catalog.py   (desde worldbox/)
"""
import json
import re
import sys
from pathlib import Path

BASE = Path(__file__).resolve().parent.parent          # worldbox/
CS = BASE / "csharp-0.51.2"
DEC_FILE = CS / "DecisionsLibrary.cs"
TASK_FILE = CS / "ai" / "behaviours" / "BehaviourTaskActorLibrary.cs"
JOB_FILE = CS / "ActorJobLibrary.cs"

NEURO_LAYERS = [
    "Layer_0_Minimal", "Layer_1_Low", "Layer_2_Moderate",
    "Layer_3_High", "Layer_4_Critical",
]

# ---------------------------------------------------------------- decisiones ---

def parse_decisions():
    lines = DEC_FILE.read_text(encoding="utf-8").splitlines()
    decisions = []
    starts = [i for i, l in enumerate(lines) if l.strip().startswith("add(new DecisionAsset")]
    if not starts:
        sys.exit("ERROR: no se encontraron decisiones en DecisionsLibrary.cs")

    # localizar el método init* que contiene cada add() (para cita)
    method_at = []  # (line_idx, method_name)
    cur = None
    for i, l in enumerate(lines):
        m = re.match(r"\tprivate void (init\w+)\(\)", l)
        if m:
            cur = m.group(1)
        method_at.append(cur)

    for s in starts:
        # límite del bloque por conteo de llaves desde `add(new DecisionAsset {`
        depth = 0
        opened = False
        end = s
        for j in range(s, len(lines)):
            for ch in lines[j]:
                if ch == "{":
                    depth += 1
                    opened = True
                elif ch == "}":
                    depth -= 1
            if opened and depth == 0:
                end = j
                break
        block = lines[s:end + 1]

        d = {
            "id": None, "priority": None, "priority_int": None,
            "task_id": None, "task": None, "cooldown": None,
            "weight": None, "weight_type": "fixed", "has_custom_weight": False,
            "has_check_launch": False, "check_launch_desc": None,
            "flags": [], "source": f"DecisionsLibrary.cs:{s + 1}",
            "init_method": method_at[s],
        }
        for raw in block:
            # sólo campos del inicializador (3 tabs de indentación exacta)
            m = re.match(r"\t\t\t(\w+) = (.+?),?\s*$", raw)
            if not m:
                continue
            key, val = m.group(1), m.group(2).rstrip(",")
            if key == "id":
                d["id"] = val.strip('"')
            elif key == "priority":
                d["priority"] = val.split(".")[-1]
                d["priority_int"] = NEURO_LAYERS.index(d["priority"])
            elif key == "task_id":
                d["task_id"] = val.strip('"')
            elif key == "cooldown":
                d["cooldown"] = int(val)
            elif key == "weight":
                d["weight"] = float(val.rstrip("f"))
            elif key == "weight_calculate_custom":
                d["weight_type"] = "custom"
                d["has_custom_weight"] = True
                d["weight"] = None
            elif key == "action_check_launch":
                d["has_check_launch"] = True
                # resumen legible de la lambda (1 línea)
                inner = val
                d["check_launch_desc"] = summarize_lambda(inner)
            elif key in ("unique", "list_civ", "list_baby", "list_animal",
                         "only_adult", "only_mob", "only_herd", "only_sapient",
                         "only_safe", "only_hungry", "city_must_be_safe",
                         "cooldown_on_launch_failure", "only_special"):
                if val.strip() == "true":
                    d["flags"].append(key)

        d["task"] = d["task_id"] if d["task_id"] else d["id"]
        decisions.append(d)
    return decisions


LAMBDA_HINTS = [
    (r"randomChance\(([\d.]+)f\)", "prob {p}"),
    (r"hasCity\(\)", "hasCity"),
    (r"!hasCity\(\)", "!hasCity"),
    (r"inOwnCityBorders\(\)", "inOwnCityBorders"),
    (r"!inOwnCityBorders\(\)", "!inOwnCityBorders"),
    (r"isHungry\(\)", "isHungry"),
    (r"!isHungry\(\)", "!isHungry"),
    (r"getNutritionRatio\(\)\s*>=\s*([\d.]+)f", "nutrition>={p}"),
    (r"hasStatus\(\"(\w+)\"\)", "status:{p}"),
    (r"hasLover\(\)", "hasLover"),
    (r"!hasLover\(\)", "!hasLover"),
    (r"canBreed\(\)", "canBreed"),
    (r"isKingdomCiv\(\)", "isCiv"),
    (r"isSexFemale\(\)", "female"),
    (r"isSexMale\(\)", "male"),
    (r"hasHouse\(\)", "hasHouse"),
    (r"hasCity\(\)\s*\?\s*true", "hasCity"),
]

def summarize_lambda(src: str) -> str:
    """Reduce una lambda decondición a una firma legible de <90 chars."""
    body = src
    if "delegate" in body or "=>" in body:
        # cuerpo entre la última '{' y la '}' final
        i = body.find("{")
        if i != -1:
            body = body[i + 1:]
    body = body.replace("\n", " ")
    # comprime espacios
    body = re.sub(r"\s+", " ", body).strip()
    # recorta devueltas triviales
    body = re.sub(r"return (true|false) \? true : false;", r"\1", body)
    body = re.sub(r"\(?\s*(!?\w+)\s*\)? \? true : false", r"\1", body)
    if len(body) > 90:
        body = body[:87] + "..."
    return body

# ------------------------------------------------------------------- tasks ----

def parse_tasks():
    """task_id -> {behs: [...], flags: [...], source} desde BehaviourTaskActorLibrary.cs"""
    lines = TASK_FILE.read_text(encoding="utf-8").splitlines()
    tasks = {}
    cur = None
    i = 0
    while i < len(lines):
        l = lines[i]
        m = re.search(r"new BehaviourTaskActor\b", l)
        if m:
            tid = None
            # el id puede estar en las siguientes 3 líneas del inicializador
            for j in range(i, min(i + 6, len(lines))):
                mi = re.match(r"\t\t\tid = \"([\w]+)\"", lines[j])
                if mi:
                    tid = mi.group(1)
                    break
            cur = {"id": tid, "behs": [], "flags": [], "source": f"BehaviourTaskActorLibrary.cs:{i + 1}"}
            if tid:
                tasks[tid] = cur
        elif cur is not None:
            mb = re.search(r"addBeh\(new (\w+)", l)
            if mb:
                cur["behs"].append(mb.group(1))
            for fl in ("cancellable_by_socialize", "cancellable_by_reproduction",
                       "in_combat", "ignore_fight_check", "diet", "is_fireman",
                       "force_hand_tool", "flag_boat_related", "move_from_block",
                       "speed_multiplier"):
                if re.search(rf"\t\t\t{fl}\s*=", l):
                    v = l.split("=", 1)[1].strip().rstrip(",")
                    cur["flags"].append(f"{fl}={v}" if fl not in
                                        ("cancellable_by_socialize", "cancellable_by_reproduction",
                                         "in_combat", "ignore_fight_check", "diet", "is_fireman",
                                         "flag_boat_related", "move_from_block") else fl)
        i += 1
    return tasks

# -------------------------------------------------------------------- jobs ----

def parse_jobs():
    lines = JOB_FILE.read_text(encoding="utf-8").splitlines()
    jobs = {}
    cur = None
    for i, l in enumerate(lines):
        if re.search(r"new ActorJob\b", l):
            cur = None
            for j in range(i, min(i + 4, len(lines))):
                mi = re.match(r"\t\t\tid = \"([\w]+)\"", lines[j])
                if mi:
                    cur = {"id": mi.group(1), "tasks": [],
                           "source": f"ActorJobLibrary.cs:{i + 1}"}
                    jobs[mi.group(1)] = cur
                    break
        elif cur is not None:
            mt = re.search(r"t\.addTask\(\"([\w]+)\"\)", l)
            if mt:
                cur["tasks"].append(mt.group(1))
    return jobs

# --------------------------------------------------------------------- main ---

def main():
    decisions = parse_decisions()
    tasks = parse_tasks()
    jobs = parse_jobs()

    # enriquecer cada decisión con su task (Beh* que ejecutará)
    for d in decisions:
        t = tasks.get(d["task"])
        d["task_exists_in_library"] = t is not None
        d["task_behs"] = t["behs"] if t else []
        d["task_source"] = t["source"] if t else None

    counts = {
        "total": len(decisions),
        "per_layer": {L: sum(1 for d in decisions if d["priority"] == L) for L in NEURO_LAYERS},
        "per_init_method": {},
        "with_custom_weight": sum(1 for d in decisions if d["has_custom_weight"]),
        "with_check_launch": sum(1 for d in decisions if d["has_check_launch"]),
        "unique": sum(1 for d in decisions if "unique" in d["flags"]),
        "cooldowns_distintos": len({d["cooldown"] for d in decisions}),
        "tasks_con_task_real": sum(1 for d in decisions if d["task_exists_in_library"]),
    }
    for d in decisions:
        counts["per_init_method"][d["init_method"]] = counts["per_init_method"].get(d["init_method"], 0) + 1

    catalog = {
        "game": "WorldBox 0.51.2 (PC, Mono) — Assembly-CSharp decompilado con ILSpy + PDB",
        "source_files": {
            "decisions": "csharp-0.51.2/DecisionsLibrary.cs",
            "tasks": "csharp-0.51.2/ai/behaviours/BehaviourTaskActorLibrary.cs",
            "jobs": "csharp-0.51.2/ActorJobLibrary.cs",
        },
        "notes": [
            "weight_type=fixed: weight numérico del softmax; custom: weight_calculate_custom(actor) lambda.",
            "cooldown en segundos de tiempo de MUNDO (isDecisionOnCooldown usa world time).",
            "flags = campos bool del DecisionAsset tal cual (DecisionsLibrary.cs + DecisionAsset.cs).",
            "'unique' = EXCLUIDA de las listas base (list_civ/animal/baby/others) en linkAssets():",
            "  sólo entra por ActorAsset.decision_ids, traits/status/profession/... (registerDecisions()).",
            "list_only_city está SIEMPRE vacía en 0.51.2 (DecisionsLibrary.cs:2103/2134: listPool5 nunca se llena).",
            "task = task_id explícito o, si no, el propio id de la decisión (DecisionHelper.cs:19-24).",
        ],
        "counts": counts,
        "neuro_layers": NEURO_LAYERS,
        "jobs": jobs,
        "decisions": decisions,
    }

    out = BASE / "scripts" / "decisions_catalog.json"
    out.write_text(json.dumps(catalog, indent=1, ensure_ascii=False), encoding="utf-8")
    print(f"OK {out.relative_to(BASE)}: {counts['total']} decisiones, "
          f"{counts['with_custom_weight']} custom weight, "
          f"{counts['with_check_launch']} con check_launch, "
          f"{counts['unique']} unique")
    for L in NEURO_LAYERS:
        print(f"  {L:20s} {counts['per_layer'][L]}")
    print(f"  tasks reales en librería: {counts['tasks_con_task_real']}/{counts['total']}")

    # ------------------------------------------------ tabla markdown ----------
    md = ["# Catálogo COMPLETO de decisiones — WorldBox 0.51.2 (C# ILSpy)",
          "",
          f"Fuente: `csharp-0.51.2/DecisionsLibrary.cs` ({counts['total']} decisiones, leído completo). "
          f"Generado por `scripts/build_decisions_catalog.py` → `scripts/decisions_catalog.json` (machine-readable).",
          "",
          "**Columnas**: `p` = capa NeuroLayer (0 Minimal … 4 Critical). `w` = weight fijo del softmax "
          "(`custom` = lambda `weight_calculate_custom`). `cd` = cooldown en segundos de mundo. "
          "`chk` = tiene lambda `action_check_launch`. `task` = task_id objetivo (o el propio id si no define). "
          "Flags abreviados: `uniq` unique · `ad` only_adult · `hun` only_hungry · `saf` only_safe · "
          "`sap` only_sapient · `mob` only_mob · `herd` only_herd · `civ_saf` city_must_be_safe · "
          "`cf` cooldown_on_launch_failure · `Lc/Lb/La` list_civ/baby/animal.",
          ""]
    for L in NEURO_LAYERS:
        md.append(f"## {L}")
        md.append("")
        md.append("| id | p | w | cd | chk | task | flags | fuente |")
        md.append("|---|---|---|---|---|---|---|---|")
        rows = [d for d in decisions if d["priority"] == L]
        rows.sort(key=lambda d: (-(d["weight"] if d["weight"] is not None else 99), d["id"]))
        for d in rows:
            w = "custom" if d["has_custom_weight"] else str(d["weight"])
            chk = "✓" if d["has_check_launch"] else ""
            fl = " ".join(abbrev_flags(d["flags"]))
            md.append(f"| `{d['id']}` | {d['priority_int']} | {w} | {d['cooldown']} | {chk} | "
                      f"`{d['task']}` | {fl} | {d['source']} |")
        md.append("")
    (BASE / "docs" / "NPC_DECISIONS_CATALOG.md").write_text("\n".join(md), encoding="utf-8")
    print(f"OK docs/NPC_DECISIONS_CATALOG.md ({sum(1 for l in md if l.startswith('| `'))} filas)")


def abbrev_flags(flags):
    M = {"unique": "uniq", "only_adult": "ad", "only_hungry": "hun", "only_safe": "saf",
         "only_sapient": "sap", "only_mob": "mob", "only_herd": "herd",
         "city_must_be_safe": "civ_saf", "cooldown_on_launch_failure": "cf",
         "list_civ": "Lc", "list_baby": "Lb", "list_animal": "La", "only_special": "spec"}
    return [M.get(f, f) for f in flags]


if __name__ == "__main__":
    main()
