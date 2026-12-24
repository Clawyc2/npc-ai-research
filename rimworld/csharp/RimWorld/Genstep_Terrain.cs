using Verse;

namespace RimWorld;

public class Genstep_Terrain : Genstep
{
	private static bool debug_WarnedMissingTerrain;

	public override void Generate()
	{
		BeachMaker.Init();
		MapGenFloatGrid mapGenFloatGrid = MapGenerator.FloatGridNamed("Elevation");
		MapGenFloatGrid mapGenFloatGrid2 = MapGenerator.FloatGridNamed("Fertility");
		TerrainGrid terrainGrid = Find.TerrainGrid;
		foreach (IntVec3 allCell in Find.Map.AllCells)
		{
			terrainGrid.SetTerrain(allCell, TerrainFrom(allCell, mapGenFloatGrid[allCell], mapGenFloatGrid2[allCell]));
		}
		BeachMaker.Cleanup();
		foreach (TerrainPatchMaker terrainPatchMaker in Find.Map.Biome.terrainPatchMakers)
		{
			terrainPatchMaker.Cleanup();
		}
	}

	private TerrainDef TerrainFrom(IntVec3 c, float elevation, float fertility)
	{
		TerrainDef terrainDef = BeachMaker.BeachTerrainAt(c);
		if (terrainDef != null)
		{
			return terrainDef;
		}
		for (int i = 0; i < Find.Map.Biome.terrainPatchMakers.Count; i++)
		{
			terrainDef = Find.Map.Biome.terrainPatchMakers[i].TerrainAt(c);
			if (terrainDef != null)
			{
				return terrainDef;
			}
		}
		terrainDef = TerrainThreshold.TerrainAtValue(Find.Map.Biome.terrainsByElevation, elevation);
		if (terrainDef != null)
		{
			return terrainDef;
		}
		terrainDef = TerrainThreshold.TerrainAtValue(Find.Map.Biome.terrainsByFertility, fertility);
		if (terrainDef != null)
		{
			return terrainDef;
		}
		if (!debug_WarnedMissingTerrain)
		{
			Log.Error("No terrain found in biome " + Find.Map.Biome.defName + " for elevation=" + elevation + ", fertility=" + fertility);
			debug_WarnedMissingTerrain = true;
		}
		return TerrainDef.Named("Sand");
	}
}
