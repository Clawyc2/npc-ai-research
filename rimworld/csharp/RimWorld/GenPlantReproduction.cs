using System;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public static class GenPlantReproduction
{
	private const float SeedEmitChancePerDay = 0.25f;

	public static void TickReproduceFrom(Plant plant)
	{
		if (plant.def.plant.shootsSeeds && !(plant.growthPercent < plant.def.plant.seedShootMinGrowthPercent) && !plant.Position.Roofed() && Rand.Value < 0.003125f)
		{
			TrySpawnSeed(plant.Position, plant.def, plant);
		}
	}

	public static void TrySpawnSeed(IntVec3 cell, ThingDef plantDef, Thing plant = null)
	{
		if (TryFindSeedTargFor(plantDef, cell, forMapGen: false, out var foundCell))
		{
			Seed seed = (Seed)ThingMaker.MakeThing(plantDef.plant.seedDef);
			GenSpawn.Spawn(seed, cell, IntRot.random);
			seed.Launch(plant, foundCell);
			if (DebugSettings.fastEcology)
			{
				seed.ForceInstantImpact();
			}
		}
	}

	public static bool TryFindSeedTargFor(ThingDef plantDef, IntVec3 plantLoc, bool forMapGen, out IntVec3 foundCell)
	{
		float radius = plantDef.plant.seedShootRadius;
		if (forMapGen)
		{
			radius = plantDef.plant.WildClusterRadiusActual;
		}
		IntRect intRect = IntRect.CenteredOn(plantLoc, Mathf.RoundToInt(radius));
		intRect.ClipInsideMap();
		int num = 0;
		int num2 = 0;
		float num3 = 0f;
		foreach (IntVec3 item in intRect)
		{
			if (item.Roofed())
			{
				continue;
			}
			Plant plant = item.GetPlant();
			if (plant != null)
			{
				num++;
				if (plant.def == plantDef)
				{
					num2++;
				}
			}
			num3 += item.GetTerrain().fertility;
		}
		float num4 = num3 * Find.Map.Biome.plantDensity;
		bool flag = (float)num > num4;
		if ((float)num > num4 * 1.25f)
		{
			foundCell = IntVec3.Invalid;
			return false;
		}
		BiomeDef curBiome = Find.Map.Biome;
		float num5 = curBiome.AllWildPlants.Sum((ThingDef pd) => curBiome.CommonalityOfPlant(pd));
		float num6 = curBiome.CommonalityOfPlant(plantDef) / num5;
		float num7 = curBiome.CommonalityOfPlant(plantDef) * plantDef.plant.wildCommonalityMaxFraction / num5;
		float num8 = num4 * num7;
		if ((float)num2 > num8)
		{
			foundCell = IntVec3.Invalid;
			return false;
		}
		float num9 = num4 * num6;
		bool flag2 = (float)num2 < num9 * 0.5f;
		if (flag && !flag2)
		{
			foundCell = IntVec3.Invalid;
			return false;
		}
		Predicate<IntVec3> validator = delegate(IntVec3 c)
		{
			if (!plantDef.CanPlantAt(c))
			{
				return false;
			}
			if (!plantLoc.WithinHorizontalDistanceOf(c, radius))
			{
				return false;
			}
			return GenSight.LineOfSight(plantLoc, c, skipFirstSquare: true) ? true : false;
		};
		return GenCellFinder.TryFindRandomMapCellNearWith(plantLoc, Mathf.CeilToInt(radius), validator, out foundCell);
	}
}
