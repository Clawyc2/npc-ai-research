using System.Collections.Generic;
using Verse;

namespace RimWorld;

public static class VerbDefsHardcodedNative
{
	public static IEnumerable<VerbProperties> AllVerbDefs()
	{
		yield return new VerbProperties
		{
			category = VerbCategory.Melee,
			label = "Melee",
			description = "Melee attack.",
			warmupTicks = 0,
			cooldownTicks = 100,
			range = 1f,
			noiseRadius = 3f,
			targetParams = 
			{
				canTargetPawns = true,
				canTargetBuildings = true,
				worldObjectTargetsMustBeAutoAttackable = true
			}
		};
		yield return new VerbProperties
		{
			category = VerbCategory.BeatFire,
			label = "Beat fire",
			description = "Beat at flames to extinguish them.",
			range = 1f,
			noiseRadius = 3f,
			targetParams = 
			{
				canTargetFires = true
			},
			warmupTicks = 0,
			cooldownTicks = 65
		};
		yield return new VerbProperties
		{
			category = VerbCategory.Ignite,
			label = "Ignite",
			description = "Start something on fire.",
			range = 1f,
			noiseRadius = 3f,
			targetParams = 
			{
				onlyTargetFlammables = true,
				canTargetBuildings = true
			},
			warmupTicks = 80,
			cooldownTicks = 80
		};
	}
}
