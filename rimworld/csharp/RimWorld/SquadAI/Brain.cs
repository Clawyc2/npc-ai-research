using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Verse;
using Verse.AI;
using VerseBase;

namespace RimWorld.SquadAI;

public class Brain : LoadReferenceable, Saveable
{
	public int loadID;

	public Faction faction;

	public List<Pawn> ownedPawns = new List<Pawn>();

	public State curState;

	public StateGraph graph;

	public int ticksInState;

	public int numPawnsLostViolently;

	public int numPawnsEverGained;

	private static readonly Material FlagTex = MaterialPool.MatFrom("UI/Overlays/SquadFlag");

	public string DebugString
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(Scribe.DebugOutputFor(this));
			stringBuilder.AppendLine("DUTIES:");
			foreach (Pawn ownedPawn in ownedPawns)
			{
				stringBuilder.AppendLine("   " + ownedPawn.Label + " - " + ownedPawn.MindState.duty);
			}
			return stringBuilder.ToString();
		}
	}

	public Brain()
	{
		Find.Map.aiSquadBrainManager.AddSquadBrain(this);
	}

	public string GetUniqueLoadID()
	{
		return loadID.ToString();
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref loadID, "loadID", 0);
		Scribe_References.LookReference(ref faction, "faction");
		Scribe_Collections.LookList(ref ownedPawns, "ownedPawns", LookMode.MapReference);
		Scribe_Values.LookValue(ref ticksInState, "ticksInState", 0);
		Scribe_Values.LookValue(ref numPawnsEverGained, "numPawnsEverGained", 0);
		Scribe_Values.LookValue(ref numPawnsLostViolently, "numPawnsLostViolently", 0);
		Scribe_References.LookReference(ref curState, "curState");
		Scribe_Deep.LookDeep(ref graph, "graph");
		if (Scribe.mode != LoadSaveMode.LoadingVars)
		{
			return;
		}
		foreach (State state in graph.states)
		{
			state.brain = this;
		}
	}

	public void Cleanup()
	{
		curState.Cleanup();
	}

	public void AddPawn(Pawn p)
	{
		if (ownedPawns.Contains(p))
		{
			Log.Error(string.Concat("SquadBrain for ", faction, " tried to add ", p, " whom it already controls."));
		}
		else
		{
			ownedPawns.Add(p);
			numPawnsEverGained++;
			curState.UpdateAllDuties();
		}
	}

	public void GotoState(State newState)
	{
		if (curState != null)
		{
			curState.Cleanup();
		}
		curState = newState;
		ticksInState = 0;
		if (curState.brain != this)
		{
			Log.Error("curState brain is " + curState.brain);
			curState.brain = this;
		}
		curState.Init();
		foreach (Transition item in graph.transitions.Where((Transition t) => t.source == curState))
		{
			item.SourceStateBecameActive();
		}
		curState.UpdateAllDuties();
		foreach (Pawn item2 in ownedPawns.ToList())
		{
			item2.jobs.EndCurrentJob(JobCondition.ForcedInterrupt);
		}
	}

	public void SquadBrainTick()
	{
		curState.StateTick();
		CheckTransitionOnSignal(TriggerSignal.ForTick);
		ticksInState++;
	}

	public void BrainUpdate()
	{
		if (DebugDrawSettings.writeSquadBrains)
		{
			IntVec3 flagLoc = curState.FlagLoc;
			if (flagLoc.IsValid)
			{
				Graphics.DrawMesh(MeshPool.plane14, flagLoc.ToVector3ShiftedWithAltitude(AltitudeLayer.BuildingTall), Quaternion.identity, FlagTex, 0);
			}
		}
	}

	public void BrainOnGUI()
	{
		if (!DebugDrawSettings.writeSquadBrains)
		{
			return;
		}
		bool flag = false;
		IntVec3 intVec = Gen.MouseWorldCell();
		IntVec3 flagLoc = curState.FlagLoc;
		if (flagLoc.IsValid && intVec == flagLoc)
		{
			flag = true;
		}
		for (int i = 0; i < ownedPawns.Count; i++)
		{
			if (intVec == ownedPawns[i].Position)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			Rect rect = new Rect(300f, 0f, 999f, 999f);
			Widgets.Label(rect, DebugString);
		}
	}

	private void RemovePawn(Pawn p)
	{
		ownedPawns.Remove(p);
		if (ownedPawns.Count == 0)
		{
			Find.SquadBrianManager.RemoveSquadBrain(this);
		}
	}

	public IEnumerable<Thing> GetAttackTargets()
	{
		IEnumerable<Thing> enumerable = GenAI.PawnTargetsFor(faction);
		if (faction.IsHostileToward(Faction.OfColony))
		{
			enumerable = enumerable.Concat(Find.ListerBuildings.allBuildingsColonistCombatTargets.Cast<Thing>());
		}
		return enumerable;
	}

	public void ReceiveMemo(string memo)
	{
		CheckTransitionOnSignal(TriggerSignal.ForMemo(memo));
	}

	public void Notify_PawnLost(Pawn pawn, PawnLostCondition cond)
	{
		if (ownedPawns.Contains(pawn))
		{
			RemovePawn(pawn);
			if (cond == PawnLostCondition.IncappedOrKilled || cond == PawnLostCondition.TakenPrisoner)
			{
				numPawnsLostViolently++;
			}
			curState.Notify_PawnLost(pawn, cond);
			TriggerSignal signal = default(TriggerSignal);
			signal.type = TriggerSignalType.PawnLost;
			signal.pawn = pawn;
			signal.condition = cond;
			CheckTransitionOnSignal(signal);
		}
		else
		{
			Log.Error(string.Concat("SquadBrain lost pawn ", pawn, " it didn't have. Condition=", cond));
		}
	}

	public void Notify_PawnTookDamage(Pawn victim, DamageInfo dinfo)
	{
		TriggerSignal signal = default(TriggerSignal);
		signal.type = TriggerSignalType.PawnDamaged;
		signal.pawn = victim;
		signal.dinfo = dinfo;
		CheckTransitionOnSignal(signal);
	}

	public void Notify_PawnAcquiredTarget(Pawn detector, Thing newTarg)
	{
	}

	private bool CheckTransitionOnSignal(TriggerSignal signal)
	{
		if (ownedPawns.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < graph.transitions.Count; i++)
		{
			if (graph.transitions[i].source == curState && graph.transitions[i].CheckSignal(this, signal))
			{
				return true;
			}
		}
		return false;
	}
}
