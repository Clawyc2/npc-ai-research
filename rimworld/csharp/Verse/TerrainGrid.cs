using System.Collections.Generic;
using RimWorld;

namespace Verse;

public class TerrainGrid : Saveable
{
	public TerrainDef[] grid;

	public TerrainGrid()
	{
		ResetGrids();
	}

	public void ResetGrids()
	{
		grid = new TerrainDef[CellIndices.NumGridCells];
	}

	public TerrainDef TerrainAt(IntVec3 c)
	{
		return grid[CellIndices.CellToIndex(c)];
	}

	public void SetTerrain(IntVec3 c, TerrainDef newTerr)
	{
		grid[CellIndices.CellToIndex(c)] = newTerr;
		IntVec3[] cardinalDirections = GenAdj.CardinalDirections;
		foreach (IntVec3 intVec in cardinalDirections)
		{
			if ((c + intVec).InBounds())
			{
				Find.Map.mapDrawer.MapChanged(c + intVec, MapChangeType.Terrain);
			}
		}
		Plant plant = c.GetPlant();
		if (plant != null && Find.FertilityGrid.FertilityAt(c) < plant.def.plant.fertilityMin)
		{
			plant.Destroy();
		}
		Find.PathGrid.RecalculatePerceivedPathCostAt(c);
	}

	public void ExposeData()
	{
		string value = string.Empty;
		if (Scribe.mode == LoadSaveMode.Saving)
		{
			value = GridSaveUtility.CompressedStringForShortGrid((IntVec3 c) => grid[CellIndices.CellToIndex(c)].shortHash);
		}
		Scribe_Values.LookValue(ref value, "terrainGridCompressed");
		if (Scribe.mode != LoadSaveMode.LoadingVars)
		{
			return;
		}
		Dictionary<ushort, TerrainDef> dictionary = new Dictionary<ushort, TerrainDef>();
		foreach (TerrainDef allDef in DefDatabase<TerrainDef>.AllDefs)
		{
			dictionary.Add(allDef.shortHash, allDef);
		}
		foreach (GridSaveUtility.LoadedGridShort item in GridSaveUtility.LoadedUShortGrid(value))
		{
			TerrainDef terrainDef = null;
			try
			{
				terrainDef = dictionary[item.val];
			}
			catch (KeyNotFoundException)
			{
				Log.Error(string.Concat("Did not find terrain def with short hash ", item.val, " for square ", item.pos, "."));
				terrainDef = TerrainDef.Named("Sand");
				dictionary.Add(item.val, terrainDef);
			}
			grid[CellIndices.CellToIndex(item.pos)] = terrainDef;
		}
	}
}
