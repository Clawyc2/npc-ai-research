using Verse;

namespace RimWorld;

public static class MapGenerator_Animals
{
	public static void Generate()
	{
		while (!WildAnimalMaker.EcosystemFull())
		{
			IntVec3 loc = RCellFinder.RandomAnimalSpawnCell_MapGen();
			WildAnimalMaker.SpawnRandomWildAnimalAt(loc);
		}
	}
}
