using System;
using System.Collections.Generic;

namespace Verse;

public static class GenAdjFast
{
	private static List<IntVec3> results = new List<IntVec3>();

	private static bool working = false;

	public static List<IntVec3> AdjacentSquares8Way(TargetPack pack)
	{
		if (pack.HasThing)
		{
			return AdjacentSquares8Way(pack.Thing);
		}
		return AdjacentSquares8Way(pack.Loc);
	}

	private static List<IntVec3> AdjacentSquares8Way(IntVec3 cell)
	{
		if (working)
		{
			throw new InvalidOperationException("GenAdjFast is already working.");
		}
		results.Clear();
		working = true;
		for (int i = 0; i < 8; i++)
		{
			results.Add(cell + GenAdj.AdjacentSquares[i]);
		}
		working = false;
		return results;
	}

	private static List<IntVec3> AdjacentSquares8Way(Thing t)
	{
		return AdjacentSquares8Way(t.Position, t.rotation, t.def.size);
	}

	public static List<IntVec3> AdjacentSquares8Way(IntVec3 thingCenter, IntRot thingRot, IntVec2 thingSize)
	{
		if (working)
		{
			throw new InvalidOperationException("GenAdjFast is already working.");
		}
		results.Clear();
		working = true;
		GenAdj.AdjustForRotation(ref thingCenter, ref thingSize, thingRot);
		int num = thingCenter.x - (thingSize.x - 1) / 2 - 1;
		int num2 = num + thingSize.x + 1;
		int num3 = thingCenter.z - (thingSize.z - 1) / 2 - 1;
		int num4 = num3 + thingSize.z + 1;
		IntVec3 item = new IntVec3(num - 1, 0, num3);
		do
		{
			item.x++;
			results.Add(item);
		}
		while (item.x < num2);
		do
		{
			item.z++;
			results.Add(item);
		}
		while (item.z < num4);
		do
		{
			item.x--;
			results.Add(item);
		}
		while (item.x > num);
		do
		{
			item.z--;
			results.Add(item);
		}
		while (item.z > num3 + 1);
		working = false;
		return results;
	}
}
