using System.Collections.Generic;
using RimWorld;

namespace Verse;

public static class MapGenerator
{
	[Unsaved]
	private static Dictionary<string, MapGenFloatGrid> genGrids;

	private static IntVec3 playerStartSpotInt = IntVec3.Invalid;

	public static MapGenFloatGrid Elevation => genGrids["Elevation"];

	public static IntVec3 PlayerStartSpot
	{
		get
		{
			if (!playerStartSpotInt.IsValid)
			{
				Log.Error("Accessing player start spot before setting it.");
				return Find.Map.Center;
			}
			return playerStartSpotInt;
		}
		set
		{
			playerStartSpotInt = value;
		}
	}

	public static void GenerateContentsIntoCurrentMap()
	{
		int seed = Find.World.info.Seed;
		seed = seed * 31 + Find.Map.WorldCoords.x;
		seed = seed * 31 + Find.Map.WorldCoords.z;
		Rand.Seed = seed;
		genGrids = new Dictionary<string, MapGenFloatGrid>();
		MapGeneratorDef random = DefDatabase<MapGeneratorDef>.GetRandom();
		foreach (Genstep genstep in random.gensteps)
		{
			genstep.Generate();
		}
		Rand.RandomizeSeedFromTime();
		MapGenerator_Plants.Generate();
		RegionAndRoomUpdater.RebuildAllRegions();
		MapGenerator_FindPlayerStartSpot.Generate();
		Genstep_ScatterThingGroups genstep_ScatterThingGroups = new Genstep_ScatterThingGroups();
		genstep_ScatterThingGroups.thingDefs.Add(ThingDefOf.Metal);
		genstep_ScatterThingGroups.thingDefs.Add(ThingDefOf.Metal);
		genstep_ScatterThingGroups.thingDefs.Add(ThingDefOf.Silver);
		genstep_ScatterThingGroups.minSpacing = 15f;
		genstep_ScatterThingGroups.countPer10kCellsRange = new FloatRange(1.4f, 1.4f);
		genstep_ScatterThingGroups.spotMustBeStandable = true;
		genstep_ScatterThingGroups.groupSizeRange = new IntRange(3, 6);
		genstep_ScatterThingGroups.stackCountRange = new IntRange(40, 60);
		genstep_ScatterThingGroups.Generate();
		Genstep_ScatterThingGroups genstep_ScatterThingGroups2 = new Genstep_ScatterThingGroups();
		genstep_ScatterThingGroups2.thingDefs.Add(ThingDefOf.MealSurvivalPack);
		genstep_ScatterThingGroups2.minSpacing = 20f;
		genstep_ScatterThingGroups2.countPer10kCellsRange = new FloatRange(0.8f, 0.8f);
		genstep_ScatterThingGroups2.spotMustBeStandable = true;
		genstep_ScatterThingGroups2.groupSizeRange = new IntRange(3, 6);
		genstep_ScatterThingGroups2.stackCountRange = new IntRange(1, 1);
		genstep_ScatterThingGroups2.Generate();
		Genstep_ScatterThingGroups genstep_ScatterThingGroups3 = new Genstep_ScatterThingGroups();
		genstep_ScatterThingGroups3.thingDefs.Add(ThingDefOf.Metal);
		genstep_ScatterThingGroups3.spotMustBeStandable = true;
		genstep_ScatterThingGroups3.groupSizeRange = new IntRange(6, 6);
		genstep_ScatterThingGroups3.stackCountRange = new IntRange(40, 60);
		genstep_ScatterThingGroups3.countAtPlayerStart = 1;
		genstep_ScatterThingGroups3.Generate();
		Genstep_ScatterThingGroups genstep_ScatterThingGroups4 = new Genstep_ScatterThingGroups();
		genstep_ScatterThingGroups4.thingDefs.Add(ThingDefOf.WoodLog);
		genstep_ScatterThingGroups4.spotMustBeStandable = true;
		genstep_ScatterThingGroups4.groupSizeRange = new IntRange(6, 6);
		genstep_ScatterThingGroups4.stackCountRange = new IntRange(40, 60);
		genstep_ScatterThingGroups4.countAtPlayerStart = 1;
		genstep_ScatterThingGroups4.Generate();
		Genstep_ScatterThingGroups genstep_ScatterThingGroups5 = new Genstep_ScatterThingGroups();
		genstep_ScatterThingGroups5.thingDefs.Add(ThingDefOf.Silver);
		genstep_ScatterThingGroups5.spotMustBeStandable = true;
		genstep_ScatterThingGroups5.groupSizeRange = new IntRange(6, 6);
		genstep_ScatterThingGroups5.stackCountRange = new IntRange(40, 60);
		genstep_ScatterThingGroups5.countAtPlayerStart = 2;
		genstep_ScatterThingGroups5.Generate();
		Genstep_ScatterThingGroups genstep_ScatterThingGroups6 = new Genstep_ScatterThingGroups();
		genstep_ScatterThingGroups6.thingDefs.Add(ThingDefOf.Silver);
		genstep_ScatterThingGroups6.spotMustBeStandable = true;
		genstep_ScatterThingGroups6.groupSizeRange = new IntRange(3, 3);
		genstep_ScatterThingGroups6.stackCountRange = new IntRange(40, 60);
		genstep_ScatterThingGroups6.countAtPlayerStart = 2;
		genstep_ScatterThingGroups6.Generate();
		MapGenerator_Colonists.Generate();
		MapGenerator_Animals.Generate();
		Find.FogGrid.GenerateInitialFogGrid();
		genGrids = null;
	}

	public static MapGenFloatGrid FloatGridNamed(string name)
	{
		if (genGrids.ContainsKey(name))
		{
			return genGrids[name];
		}
		MapGenFloatGrid mapGenFloatGrid = new MapGenFloatGrid(name);
		genGrids.Add(name, mapGenFloatGrid);
		return mapGenFloatGrid;
	}
}
