using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class ResearchManager : Saveable
{
	public ResearchProjectDef currentProj;

	private Dictionary<ResearchProjectDef, float> progress = new Dictionary<ResearchProjectDef, float>();

	public bool ProjectsAreAvailable => DefDatabase<ResearchProjectDef>.AllDefs.Where((ResearchProjectDef pr) => !pr.IsFinished).Any();

	public void ExposeData()
	{
		Scribe_Defs.LookDef(ref currentProj, "currentProj");
		Scribe_Collections.LookDictionary(ref progress, "progress", LookMode.DefReference, LookMode.Value);
	}

	public void DebugSetAllProjectsFinished()
	{
		progress.Clear();
		foreach (ResearchProjectDef allDef in DefDatabase<ResearchProjectDef>.AllDefs)
		{
			progress.Add(allDef, allDef.totalCost);
		}
	}

	public float PercentComplete(ResearchProjectDef def)
	{
		return ProgressOf(def) / def.totalCost;
	}

	public bool IsFinished(ResearchProjectDef def)
	{
		return ProgressOf(def) >= def.totalCost;
	}

	public float ProgressOf(ResearchProjectDef def)
	{
		if (progress.TryGetValue(def, out var value))
		{
			return value;
		}
		progress.Add(def, 0f);
		return 0f;
	}

	public void MakeProgress(float amount)
	{
		if (currentProj == null)
		{
			Debug.LogError("Researched without having an active project.");
			return;
		}
		if (DebugSettings.fastResearch)
		{
			amount *= 500f;
		}
		float num = ProgressOf(currentProj);
		num += amount;
		progress[currentProj] = num;
		if (currentProj.IsFinished)
		{
			string text = "ResearchFinished".Translate(currentProj.label) + "\n\n" + currentProj.descriptionDiscovered;
			DiaNode diaNode = new DiaNode(text);
			diaNode.options.Add(DiaOption.DefaultOK);
			DiaOption diaOption = new DiaOption("ResearchScreen".Translate());
			diaOption.resolveTree = true;
			diaOption.action = delegate
			{
				Find.UIRoot.layers.Add(new Dialog_Research());
			};
			diaNode.options.Add(diaOption);
			Find.UIMapRoot.layers.Add(new Dialog_NodeTree(diaNode));
			currentProj = null;
			ReapplyAllMods();
		}
	}

	public void ReapplyAllMods()
	{
		foreach (ResearchProjectDef allDef in DefDatabase<ResearchProjectDef>.AllDefs)
		{
			if (IsFinished(allDef))
			{
				allDef.ReapplyAllMods();
			}
		}
	}
}
