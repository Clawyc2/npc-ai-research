using System.Collections.Generic;

namespace Verse;

public static class FogFloodFiller
{
	public static void FloodUnfogRecursive(IntVec3 root)
	{
		if (!Find.FogGrid.IsFogged(root) || Find.FogGrid.ShouldBeFogged(root))
		{
			return;
		}
		Find.FogGrid.Unfog(root);
		foreach (IntVec3 item in root.AdjacentSquares8WayInBounds())
		{
			FloodUnfogRecursive(item);
		}
	}

	public static void FloodUnfogQueue(IntVec3 root)
	{
		bool[] fogGrid = Find.FogGrid.fogGrid;
		FogGrid fogGrid2 = Find.FogGrid;
		Stack<IntVec3> stack = new Stack<IntVec3>();
		stack.Push(root);
		while (stack.Count > 0)
		{
			IntVec3 intVec = stack.Pop();
			if (!fogGrid[CellIndices.CellToIndex(intVec)] || fogGrid2.ShouldBeFogged(intVec))
			{
				continue;
			}
			fogGrid2.Unfog(intVec);
			foreach (IntVec3 item in intVec.AdjacentSquares8WayInBounds())
			{
				stack.Push(item);
			}
		}
	}
}
