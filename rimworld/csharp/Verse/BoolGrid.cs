namespace Verse;

public class BoolGrid : Saveable
{
	public bool[] grid;

	private int trueCount;

	private MapChangeType mapChangeType;

	public int TrueCount => trueCount;

	public BoolGrid(MapChangeType mapChangeType)
	{
		this.mapChangeType = mapChangeType;
		if (grid == null)
		{
			grid = new bool[CellIndices.NumGridCells];
		}
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref trueCount, "trueCount", 0);
		GridSaveUtility.ExposeBoolGrid(ref grid, "grid");
	}

	public void Set(IntVec3 c, bool value)
	{
		if (!c.InBounds())
		{
			return;
		}
		int num = CellIndices.CellToIndex(c);
		if (grid[num] != value)
		{
			Find.MapDrawer.MapChanged(c, mapChangeType);
			grid[num] = value;
			if (value)
			{
				trueCount++;
			}
			else
			{
				trueCount--;
			}
		}
	}

	public bool Get(IntVec3 c)
	{
		if (!c.InBounds())
		{
			return false;
		}
		return grid[CellIndices.CellToIndex(c)];
	}
}
