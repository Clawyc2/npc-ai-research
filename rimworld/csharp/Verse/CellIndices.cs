using System;
using System.Collections.Generic;

namespace Verse;

public static class CellIndices
{
	private static int gridSizeXMinus1;

	private static int gridSizeZLog2;

	public static int gridSizeX;

	public static int gridSizeZ;

	public static int NumGridCells => gridSizeX * gridSizeZ;

	public static IEnumerable<int> AllCellIndicesOnMap
	{
		get
		{
			for (int i = 0; i < NumGridCells; i++)
			{
				IntVec3 c = IndexToCell(i);
				if (c.InBounds())
				{
					yield return i;
				}
			}
		}
	}

	public static void Reinit()
	{
		gridSizeX = Find.Map.info.PowerOfTwoOverMapSize;
		gridSizeZ = Find.Map.info.PowerOfTwoOverMapSize;
		gridSizeXMinus1 = gridSizeX - 1;
		gridSizeZLog2 = (int)Math.Log(gridSizeZ, 2.0);
	}

	public static int CellToIndex(IntVec3 c)
	{
		return (c.z << gridSizeZLog2) + c.x;
	}

	public static int CellToIndex(int x, int z)
	{
		return (z << gridSizeZLog2) + x;
	}

	public static IntVec3 IndexToCell(int ind)
	{
		int newX = ind & gridSizeXMinus1;
		int newZ = ind >> gridSizeZLog2;
		return new IntVec3(newX, 0, newZ);
	}
}
