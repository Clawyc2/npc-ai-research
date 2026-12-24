using Verse;

namespace RimWorld.Planet;

public class WorldGrid
{
	private WorldSquare[,] grid;

	public WorldGrid()
	{
		grid = new WorldSquare[Find.World.Size.x, Find.World.Size.z];
	}

	public void Set(IntVec2 sq, WorldSquare sqDef)
	{
		if (grid[sq.x, sq.z] != sqDef)
		{
			grid[sq.x, sq.z] = sqDef;
		}
	}

	public WorldSquare Get(IntVec2 sq)
	{
		return grid[sq.x, sq.z];
	}
}
