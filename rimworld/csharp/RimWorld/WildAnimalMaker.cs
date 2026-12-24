using UnityEngine;
using Verse;

namespace RimWorld;

public static class WildAnimalMaker
{
	private static float DesiredEcosystemWeight
	{
		get
		{
			int num = (int)(10000f / Find.Map.Biome.animalDensity);
			return Find.Map.Area / num;
		}
	}

	public static void SpawnRandomWildAnimalAt(IntVec3 loc)
	{
		PawnKindDef pawnKindDef = Find.Map.Biome.AllWildAnimals.RandomElementByWeight((PawnKindDef def) => Find.Map.Biome.CommonalityOfAnimal(def) / def.wildSpawn_GroupSizeRange.Average);
		int randomInRange = pawnKindDef.wildSpawn_GroupSizeRange.RandomInRange;
		int squareRadius = Mathf.CeilToInt(Mathf.Sqrt(pawnKindDef.wildSpawn_GroupSizeRange.max));
		for (int i = 0; i < randomInRange; i++)
		{
			IntVec3 loc2 = GenCellFinder.RandomStandableClosewalkCellNear(loc, squareRadius);
			Pawn newThing = PawnGenerator.GeneratePawn(pawnKindDef, null);
			GenSpawn.Spawn(newThing, loc2);
		}
	}

	public static bool EcosystemFull()
	{
		float num = 0f;
		foreach (Pawn allPawn in Find.ListerPawns.AllPawns)
		{
			if (allPawn.kindDef.wildSpawn_spawnWild)
			{
				num += allPawn.kindDef.wildSpawn_EcoSystemWeight;
			}
		}
		return num >= DesiredEcosystemWeight;
	}
}
