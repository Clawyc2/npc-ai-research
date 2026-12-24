using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public class FactionDef : Def
{
	public NameMakerDef factionNameMaker;

	public string fixedName;

	public bool humanoidFaction = true;

	public bool hidden;

	public List<SpawnGroup> spawnGroups;

	public string pawnsPlural = "characters";

	public float raidCommonality;

	public bool canFlee = true;

	public bool canSiege;

	public bool canStageAttacks;

	public int requiredCountAtGameStart;

	public bool canMakeRandomly;

	public NameMakerDef pawnNameMaker;

	public TechLevel techLevel;

	public string backstoryCategory;

	public List<string> hairTags = new List<string>();

	public FloatRange startingGoodwill = FloatRange.zero;

	public FloatRange naturalColonyGoodwill = FloatRange.zero;

	public float goodwillDailyGain = 1f;

	public float goodwillDailyFall = 1f;

	public bool CanSpawnFromPoints(float points)
	{
		return spawnGroups.Select((SpawnGroup sg) => sg.Cost).Min() <= points;
	}

	public static FactionDef Named(string defName)
	{
		return DefDatabase<FactionDef>.GetNamed(defName);
	}

	public override IEnumerable<string> ConfigErrors()
	{
		foreach (string item in base.ConfigErrors())
		{
			yield return item;
		}
		if (factionNameMaker == null && fixedName == null)
		{
			yield return "FactionTypeDef " + defName + " lacks a factionNameMaker and a fixedName.";
		}
		if (techLevel == TechLevel.Undefined)
		{
			yield return defName + " has no tech level.";
		}
		if (humanoidFaction)
		{
			if (backstoryCategory == null)
			{
				yield return defName + " is humanoidFaction but has no backstory category.";
			}
			if (hairTags.Count == 0)
			{
				yield return defName + " is humanoidFaction but has no hairTags.";
			}
		}
	}
}
