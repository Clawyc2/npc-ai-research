using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class ThoughtDef : Def
{
	public float baseMoodEffect;

	public int stackLimit = 1;

	public float stackedEffectMultiplier = 0.75f;

	public int duration = 1;

	public bool validWhileBroken;

	public ThoughtDef nextThought;

	public ThoughtPredicate activePredicate;

	public List<TraitDef> nullifyingTraits;

	public List<TraitDef> requiredTraits;

	public PawnStatDef effectMultiplyingStat;

	public static ThoughtDef Named(string defName)
	{
		return DefDatabase<ThoughtDef>.GetNamed(defName);
	}

	public override IEnumerable<string> ConfigErrors()
	{
		foreach (string item in base.ConfigErrors())
		{
			yield return item;
		}
		if (activePredicate != null && nextThought != null)
		{
			yield return defName + " has a nextThought but also has an active condition. nextThought only works for memories.";
		}
		if (activePredicate != null && duration > 1)
		{
			yield return defName + " has duration > 1 but also has an active condition. Duration only works for memories.";
		}
	}
}
