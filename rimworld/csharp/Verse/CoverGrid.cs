namespace Verse;

public class CoverGrid
{
	public Thing[] coverGrid;

	public CoverGrid()
	{
		coverGrid = new Thing[CellIndices.NumGridCells];
	}

	public void Register(Thing t)
	{
		if (t.def.Fillage == FillCategory.None)
		{
			return;
		}
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(t))
		{
			DetermineBestCoverInCell(item);
		}
	}

	public void DeRegister(Thing oldCover)
	{
		if (oldCover.def.Fillage == FillCategory.None)
		{
			return;
		}
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(oldCover))
		{
			DetermineBestCoverInCell(item, oldCover);
		}
	}

	private void DetermineBestCoverInCell(IntVec3 c, Thing ignoreThing = null)
	{
		Thing thing = null;
		float num = 0.001f;
		foreach (Thing item in Find.ThingGrid.ThingsAt(c))
		{
			if (item != ignoreThing && !item.Destroyed && item.SpawnedInWorld && item.def.fillPercent > num)
			{
				thing = item;
				num = item.def.fillPercent;
			}
		}
		coverGrid[CellIndices.CellToIndex(c)] = thing;
	}

	public Thing CoverAt(IntVec3 c)
	{
		return coverGrid[CellIndices.CellToIndex(c)];
	}
}
