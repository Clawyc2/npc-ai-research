using System.Collections.Generic;
using RimWorld;

namespace Verse.AI;

public class PathGrid
{
	private const int ImpassableThreshold = 10000;

	public int[] pathGrid;

	public PathGrid()
	{
		ResetPathGrid();
	}

	public void ResetPathGrid()
	{
		pathGrid = new int[CellIndices.NumGridCells];
	}

	public bool Walkable(IntVec3 loc)
	{
		if (!loc.InBounds())
		{
			return false;
		}
		return pathGrid[CellIndices.CellToIndex(loc)] < 10000;
	}

	public bool WalkableFast(IntVec3 loc)
	{
		return pathGrid[CellIndices.CellToIndex(loc)] < 10000;
	}

	public int PerceivedPathCostAt(IntVec3 loc)
	{
		return pathGrid[CellIndices.CellToIndex(loc)];
	}

	public void RecalculatePerceivedPathCostUnderThing(Thing t)
	{
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(t))
		{
			RecalculatePerceivedPathCostAt(item);
		}
	}

	public void RecalculatePerceivedPathCostAt(IntVec3 c)
	{
		if (c.InBounds())
		{
			pathGrid[CellIndices.CellToIndex(c)] = CalculatedCostAt(c, perceived: true);
		}
	}

	public void RecalculateAllPerceivedPathCosts()
	{
		foreach (IntVec3 allCell in Find.Map.AllCells)
		{
			RecalculatePerceivedPathCostAt(allCell);
		}
	}

	public static int CalculatedCostAt(IntVec3 loc, bool perceived)
	{
		int num = 0;
		TerrainDef terrainDef = Find.TerrainGrid.TerrainAt(loc);
		if (terrainDef != null)
		{
			num += terrainDef.pathCost;
		}
		List<Thing> list = Find.ThingGrid.ThingsListAt(loc);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].def.passability == Traversability.Impassable)
			{
				return 10001;
			}
			num += list[i].def.pathCost;
		}
		if (perceived)
		{
			IntVec3[] adjacentSquaresAndInside = GenAdj.AdjacentSquaresAndInside;
			for (int j = 0; j < adjacentSquaresAndInside.Length; j++)
			{
				IntVec3 intVec = adjacentSquaresAndInside[j];
				IntVec3 c = loc + intVec;
				Fire fire = Find.ThingGrid.ThingAt<Fire>(c);
				if (fire != null && fire.parent == null)
				{
					num = ((intVec.x != 0 || intVec.z != 0) ? (num + 150) : (num + 1000));
				}
			}
		}
		return num;
	}
}
