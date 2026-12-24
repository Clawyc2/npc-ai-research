using System;
using System.Collections.Generic;

namespace Verse;

public static class GenCellFinder
{
	public static IntVec3 RandomCell()
	{
		return new IntVec3(Rand.Range(0, Find.Map.Size.x), 0, Rand.Range(0, Find.Map.Size.z));
	}

	public static IntVec3 RandomCellWith(Predicate<IntVec3> validator)
	{
		TryGetRandomCellWith(validator, out var foundCell);
		return foundCell;
	}

	public static bool TryGetRandomCellWith(Predicate<IntVec3> validator, out IntVec3 foundCell)
	{
		int num = 0;
		IntVec3 intVec;
		do
		{
			intVec = RandomCell();
			if (validator(intVec))
			{
				foundCell = intVec;
				return true;
			}
			num++;
		}
		while (num <= 1000);
		Log.Error("Failed to find cell satisfying validator.");
		foundCell = intVec;
		return false;
	}

	public static IntVec3 RandomEdgeCell()
	{
		IntVec3 result = default(IntVec3);
		if (Rand.Value < 0.5f)
		{
			if (Rand.Value < 0.5f)
			{
				result.x = 0;
			}
			else
			{
				result.x = Find.Map.Size.x - 1;
			}
			result.z = Rand.Range(0, Find.Map.Size.z);
		}
		else
		{
			if (Rand.Value < 0.5f)
			{
				result.z = 0;
			}
			else
			{
				result.z = Find.Map.Size.z - 1;
			}
			result.x = Rand.Range(0, Find.Map.Size.x);
		}
		return result;
	}

	public static IntVec3 RandomEdgeCellWith(Predicate<IntVec3> validator)
	{
		bool succeeded;
		return RandomEdgeCellWith(validator, out succeeded);
	}

	public static IntVec3 RandomEdgeCellWith(Predicate<IntVec3> validator, out bool succeeded)
	{
		int num = 0;
		IntVec3 intVec;
		do
		{
			intVec = RandomEdgeCell();
			if (validator(intVec))
			{
				succeeded = true;
				return intVec;
			}
			num++;
		}
		while (num <= 100);
		succeeded = false;
		return intVec;
	}

	public static IntVec3 RandomNotEdgeCell(int minEdgeDistance)
	{
		int newX = Rand.Range(minEdgeDistance, Find.Map.Size.x - minEdgeDistance);
		int newZ = Rand.Range(minEdgeDistance, Find.Map.Size.z - minEdgeDistance);
		return new IntVec3(newX, 0, newZ);
	}

	public static bool TryFindRandomNotEdgeCellWith(int minEdgeDistance, Predicate<IntVec3> validator, out IntVec3 loc)
	{
		int num = 0;
		do
		{
			loc = RandomNotEdgeCell(minEdgeDistance);
			if (validator(loc))
			{
				return true;
			}
			num++;
		}
		while (num <= 500);
		return false;
	}

	public static IntVec3 RandomStandableClosewalkCellNear(IntVec3 loc, int squareRadius)
	{
		Predicate<IntVec3> validator = (IntVec3 sq) => sq.InBounds() && sq.Standable() && !Find.PawnDestinationManager.DestinationIsReserved(sq) && loc.WithinRegions(sq, 9, RegionTraverseParameters.For(TraverseMode.NoPassDoors));
		if (!TryFindRandomMapCellNearWith(loc, squareRadius, validator, out var foundSq))
		{
			Log.Error("Could not find RandomStandableLOSSquareNear " + loc);
		}
		return foundSq;
	}

	public static bool TryFindRandomMapCellNearWith(IntVec3 searchRoot, int squareRadius, Predicate<IntVec3> validator, out IntVec3 foundSq)
	{
		int num = searchRoot.x - squareRadius;
		int num2 = searchRoot.x + squareRadius;
		int num3 = searchRoot.z - squareRadius;
		int num4 = searchRoot.z + squareRadius;
		if (num < 0)
		{
			num = 0;
		}
		if (num3 < 0)
		{
			num3 = 0;
		}
		if (num2 > Find.Map.Size.x)
		{
			num2 = Find.Map.Size.x;
		}
		if (num4 > Find.Map.Size.z)
		{
			num4 = Find.Map.Size.z;
		}
		int num5 = 0;
		do
		{
			IntVec3 intVec = new IntVec3(Rand.RangeInclusive(num, num2), 0, Rand.RangeInclusive(num3, num4));
			if (validator == null || validator(intVec))
			{
				foundSq = intVec;
				return true;
			}
			num5++;
		}
		while (num5 <= 20);
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		for (int i = num; i <= num2; i++)
		{
			list.Add(i);
		}
		for (int j = num3; j <= num4; j++)
		{
			list2.Add(j);
		}
		list.Shuffle();
		list2.Shuffle();
		for (int k = 0; k < list.Count; k++)
		{
			for (int l = 0; l < list2.Count; l++)
			{
				IntVec3 intVec = new IntVec3(list[k], 0, list2[l]);
				if (validator(intVec))
				{
					foundSq = intVec;
					return true;
				}
			}
		}
		foundSq = searchRoot;
		return false;
	}
}
