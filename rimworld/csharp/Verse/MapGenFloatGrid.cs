namespace Verse;

public class MapGenFloatGrid
{
	private float[] grid;

	public float this[IntVec3 c]
	{
		get
		{
			return grid[CellIndices.CellToIndex(c)];
		}
		set
		{
			grid[CellIndices.CellToIndex(c)] = value;
		}
	}

	public MapGenFloatGrid(string name)
	{
		grid = new float[CellIndices.NumGridCells];
	}
}
