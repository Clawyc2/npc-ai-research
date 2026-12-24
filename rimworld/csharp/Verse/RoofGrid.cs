namespace Verse;

public class RoofGrid : Saveable
{
	private ushort[] roofGrid;

	public RoofGrid()
	{
		ResetGrids();
	}

	public void ResetGrids()
	{
		roofGrid = new ushort[CellIndices.NumGridCells];
	}

	public void ExposeData()
	{
		string value = string.Empty;
		if (Scribe.mode == LoadSaveMode.Saving)
		{
			RoofMaker.InstantFinishAll();
			value = GridSaveUtility.CompressedStringForShortGrid((IntVec3 c) => roofGrid[CellIndices.CellToIndex(c)]);
		}
		Scribe_Values.LookValue(ref value, "roofs");
		if (Scribe.mode != LoadSaveMode.LoadingVars)
		{
			return;
		}
		foreach (GridSaveUtility.LoadedGridShort item in GridSaveUtility.LoadedUShortGrid(value))
		{
			SetRoof(item.pos, DefDatabase<RoofDef>.GetByShortHash(item.val));
		}
	}

	public bool Roofed(int x, int z)
	{
		return roofGrid[CellIndices.CellToIndex(x, z)] != 0;
	}

	public bool Roofed(IntVec3 c)
	{
		return roofGrid[CellIndices.CellToIndex(c)] != 0;
	}

	public RoofDef RoofDefAt(IntVec3 c)
	{
		return DefDatabase<RoofDef>.GetByShortHash(roofGrid[CellIndices.CellToIndex(c)]);
	}

	public void SetRoof(IntVec3 c, RoofDef def)
	{
		ushort num = def?.shortHash ?? 0;
		if (roofGrid[CellIndices.CellToIndex(c)] != num)
		{
			roofGrid[CellIndices.CellToIndex(c)] = num;
			Find.GlowGrid.MarkGlowGridDirty(c);
			Find.MapDrawer.MapChanged(c, MapChangeType.Roofs);
		}
	}

	public void DebugDrawRoots()
	{
		if (!DebugDrawSettings.drawRoofs)
		{
			return;
		}
		foreach (IntVec3 allCell in Find.Map.AllCells)
		{
			if (Roofed(allCell))
			{
				DebugRender.RenderSquare(allCell);
			}
		}
	}
}
