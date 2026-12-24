using System;
using System.Collections.Generic;

namespace Verse;

public class ResearchProjectDef : Def
{
	public string descriptionDiscovered;

	public float totalCost = 1000f;

	public List<ResearchProjectDef> prerequisites = new List<ResearchProjectDef>();

	private List<ResearchMod> researchMods = new List<ResearchMod>();

	public bool PrereqsFulfilled
	{
		get
		{
			foreach (ResearchProjectDef prerequisite in prerequisites)
			{
				if (!prerequisite.IsFinished)
				{
					return false;
				}
			}
			return true;
		}
	}

	public bool IsFinished => Find.ResearchManager.IsFinished(this);

	public float PercentComplete => Find.ResearchManager.PercentComplete(this);

	public float Progress => Find.ResearchManager.ProgressOf(this);

	public string ProgressNumbersString => (Progress / 10f).ToString("#######0") + " / " + (totalCost / 10f).ToString("#######0");

	public override void PostLoad()
	{
		base.PostLoad();
		if (descriptionDiscovered == null)
		{
			descriptionDiscovered = description;
		}
	}

	public static ResearchProjectDef Named(string defName)
	{
		return DefDatabase<ResearchProjectDef>.GetNamed(defName);
	}

	public void ReapplyAllMods()
	{
		foreach (ResearchMod researchMod in researchMods)
		{
			try
			{
				researchMod.Apply();
			}
			catch (Exception ex)
			{
				Log.Error(string.Concat("Exception applying research mod for project ", this, ": ", ex.ToString()));
			}
		}
	}
}
