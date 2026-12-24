using System.Collections.Generic;

namespace Verse;

public static class GenAdj
{
	public static IntVec3[] CardinalDirections;

	public static IntVec3[] CardinalDirectionsAndInside;

	public static IntVec3[] CardinalDirectionsAround;

	public static IntVec3[] CornerDirections;

	public static IntVec3[] CornerDirectionsAround;

	public static IntVec3[] AdjacentSquares;

	public static IntVec3[] AdjacentSquaresAndInside;

	public static IntVec3[] AdjacentSquaresAround;

	public static IntVec3[] AdjacentSquaresAroundBottom;

	public static IEnumerable<IntVec3> AdjacentSquares8WayRandomized
	{
		get
		{
			List<int> selectorList = new List<int>();
			for (int j = 0; j < 8; j++)
			{
				selectorList.Add(j);
			}
			selectorList.Shuffle();
			for (int i = 0; i < 8; i++)
			{
				yield return AdjacentSquares[selectorList[i]];
			}
		}
	}

	static GenAdj()
	{
		CardinalDirections = new IntVec3[4];
		CardinalDirectionsAndInside = new IntVec3[5];
		CardinalDirectionsAround = new IntVec3[4];
		CornerDirections = new IntVec3[4];
		CornerDirectionsAround = new IntVec3[4];
		AdjacentSquares = new IntVec3[8];
		AdjacentSquaresAndInside = new IntVec3[9];
		AdjacentSquaresAround = new IntVec3[8];
		AdjacentSquaresAroundBottom = new IntVec3[9];
		SetupAdjacencyTables();
	}

	private static void SetupAdjacencyTables()
	{
		ref IntVec3 reference = ref CardinalDirections[0];
		reference = new IntVec3(0, 0, 1);
		ref IntVec3 reference2 = ref CardinalDirections[1];
		reference2 = new IntVec3(1, 0, 0);
		ref IntVec3 reference3 = ref CardinalDirections[2];
		reference3 = new IntVec3(0, 0, -1);
		ref IntVec3 reference4 = ref CardinalDirections[3];
		reference4 = new IntVec3(-1, 0, 0);
		ref IntVec3 reference5 = ref CardinalDirectionsAndInside[0];
		reference5 = new IntVec3(0, 0, 1);
		ref IntVec3 reference6 = ref CardinalDirectionsAndInside[1];
		reference6 = new IntVec3(1, 0, 0);
		ref IntVec3 reference7 = ref CardinalDirectionsAndInside[2];
		reference7 = new IntVec3(0, 0, -1);
		ref IntVec3 reference8 = ref CardinalDirectionsAndInside[3];
		reference8 = new IntVec3(-1, 0, 0);
		ref IntVec3 reference9 = ref CardinalDirectionsAndInside[4];
		reference9 = new IntVec3(0, 0, 0);
		ref IntVec3 reference10 = ref CardinalDirectionsAround[0];
		reference10 = new IntVec3(0, 0, -1);
		ref IntVec3 reference11 = ref CardinalDirectionsAround[1];
		reference11 = new IntVec3(-1, 0, 0);
		ref IntVec3 reference12 = ref CardinalDirectionsAround[2];
		reference12 = new IntVec3(0, 0, 1);
		ref IntVec3 reference13 = ref CardinalDirectionsAround[3];
		reference13 = new IntVec3(1, 0, 0);
		ref IntVec3 reference14 = ref CornerDirections[0];
		reference14 = new IntVec3(-1, 0, -1);
		ref IntVec3 reference15 = ref CornerDirections[1];
		reference15 = new IntVec3(-1, 0, 1);
		ref IntVec3 reference16 = ref CornerDirections[2];
		reference16 = new IntVec3(1, 0, 1);
		ref IntVec3 reference17 = ref CornerDirections[3];
		reference17 = new IntVec3(1, 0, -1);
		ref IntVec3 reference18 = ref CornerDirectionsAround[0];
		reference18 = new IntVec3(-1, 0, -1);
		ref IntVec3 reference19 = ref CornerDirectionsAround[1];
		reference19 = new IntVec3(-1, 0, 1);
		ref IntVec3 reference20 = ref CornerDirectionsAround[2];
		reference20 = new IntVec3(1, 0, 1);
		ref IntVec3 reference21 = ref CornerDirectionsAround[3];
		reference21 = new IntVec3(1, 0, -1);
		ref IntVec3 reference22 = ref AdjacentSquares[0];
		reference22 = new IntVec3(0, 0, 1);
		ref IntVec3 reference23 = ref AdjacentSquares[1];
		reference23 = new IntVec3(1, 0, 0);
		ref IntVec3 reference24 = ref AdjacentSquares[2];
		reference24 = new IntVec3(0, 0, -1);
		ref IntVec3 reference25 = ref AdjacentSquares[3];
		reference25 = new IntVec3(-1, 0, 0);
		ref IntVec3 reference26 = ref AdjacentSquares[4];
		reference26 = new IntVec3(1, 0, -1);
		ref IntVec3 reference27 = ref AdjacentSquares[5];
		reference27 = new IntVec3(1, 0, 1);
		ref IntVec3 reference28 = ref AdjacentSquares[6];
		reference28 = new IntVec3(-1, 0, 1);
		ref IntVec3 reference29 = ref AdjacentSquares[7];
		reference29 = new IntVec3(-1, 0, -1);
		ref IntVec3 reference30 = ref AdjacentSquaresAndInside[0];
		reference30 = new IntVec3(0, 0, 1);
		ref IntVec3 reference31 = ref AdjacentSquaresAndInside[1];
		reference31 = new IntVec3(1, 0, 0);
		ref IntVec3 reference32 = ref AdjacentSquaresAndInside[2];
		reference32 = new IntVec3(0, 0, -1);
		ref IntVec3 reference33 = ref AdjacentSquaresAndInside[3];
		reference33 = new IntVec3(-1, 0, 0);
		ref IntVec3 reference34 = ref AdjacentSquaresAndInside[4];
		reference34 = new IntVec3(1, 0, -1);
		ref IntVec3 reference35 = ref AdjacentSquaresAndInside[5];
		reference35 = new IntVec3(1, 0, 1);
		ref IntVec3 reference36 = ref AdjacentSquaresAndInside[6];
		reference36 = new IntVec3(-1, 0, 1);
		ref IntVec3 reference37 = ref AdjacentSquaresAndInside[7];
		reference37 = new IntVec3(-1, 0, -1);
		ref IntVec3 reference38 = ref AdjacentSquaresAndInside[8];
		reference38 = new IntVec3(0, 0, 0);
		ref IntVec3 reference39 = ref AdjacentSquaresAround[0];
		reference39 = new IntVec3(0, 0, 1);
		ref IntVec3 reference40 = ref AdjacentSquaresAround[1];
		reference40 = new IntVec3(1, 0, 1);
		ref IntVec3 reference41 = ref AdjacentSquaresAround[2];
		reference41 = new IntVec3(1, 0, 0);
		ref IntVec3 reference42 = ref AdjacentSquaresAround[3];
		reference42 = new IntVec3(1, 0, -1);
		ref IntVec3 reference43 = ref AdjacentSquaresAround[4];
		reference43 = new IntVec3(0, 0, -1);
		ref IntVec3 reference44 = ref AdjacentSquaresAround[5];
		reference44 = new IntVec3(-1, 0, -1);
		ref IntVec3 reference45 = ref AdjacentSquaresAround[6];
		reference45 = new IntVec3(-1, 0, 0);
		ref IntVec3 reference46 = ref AdjacentSquaresAround[7];
		reference46 = new IntVec3(-1, 0, 1);
		ref IntVec3 reference47 = ref AdjacentSquaresAroundBottom[0];
		reference47 = new IntVec3(0, 0, -1);
		ref IntVec3 reference48 = ref AdjacentSquaresAroundBottom[1];
		reference48 = new IntVec3(-1, 0, -1);
		ref IntVec3 reference49 = ref AdjacentSquaresAroundBottom[2];
		reference49 = new IntVec3(-1, 0, 0);
		ref IntVec3 reference50 = ref AdjacentSquaresAroundBottom[3];
		reference50 = new IntVec3(-1, 0, 1);
		ref IntVec3 reference51 = ref AdjacentSquaresAroundBottom[4];
		reference51 = new IntVec3(0, 0, 1);
		ref IntVec3 reference52 = ref AdjacentSquaresAroundBottom[5];
		reference52 = new IntVec3(1, 0, 1);
		ref IntVec3 reference53 = ref AdjacentSquaresAroundBottom[6];
		reference53 = new IntVec3(1, 0, 0);
		ref IntVec3 reference54 = ref AdjacentSquaresAroundBottom[7];
		reference54 = new IntVec3(1, 0, -1);
		ref IntVec3 reference55 = ref AdjacentSquaresAroundBottom[8];
		reference55 = new IntVec3(0, 0, 0);
	}

	public static IntVec3 RandomAdjSquare8Way(this IntVec3 root)
	{
		return root + AdjacentSquares[Rand.RangeInclusive(0, 7)];
	}

	public static IntVec3 RandomAdjSquareCardinal(this IntVec3 root)
	{
		return root + CardinalDirections[Rand.RangeInclusive(0, 3)];
	}

	public static IEnumerable<IntVec3> AdjacentSquaresCardinal(this IntVec3 root)
	{
		for (int i = 0; i < 4; i++)
		{
			yield return root + CardinalDirections[i];
		}
	}

	public static IEnumerable<IntVec3> AdjacentSquaresCardinalInBounds(this IntVec3 root)
	{
		for (int i = 0; i < 4; i++)
		{
			IntVec3 neigh = root + CardinalDirections[i];
			if (neigh.InBounds())
			{
				yield return neigh;
			}
		}
	}

	public static IEnumerable<IntVec3> AdjacentSquares8Way(this IntVec3 root)
	{
		for (int i = 0; i < 8; i++)
		{
			yield return root + AdjacentSquares[i];
		}
	}

	public static IEnumerable<IntVec3> AdjacentSquares8WayInBounds(this IntVec3 root)
	{
		for (int i = 0; i < 8; i++)
		{
			IntVec3 neigh = root + AdjacentSquares[i];
			if (neigh.InBounds())
			{
				yield return neigh;
			}
		}
	}

	public static IEnumerable<IntVec3> AdjacentSquares8WayAndInside(this IntVec3 root)
	{
		yield return root;
		for (int i = 0; i < 8; i++)
		{
			yield return root + AdjacentSquares[i];
		}
	}

	public static IEnumerable<IntVec3> AdjacentSquares8WayAndInside(this Thing thing)
	{
		IntVec3 center = thing.Position;
		IntVec2 size = thing.def.size;
		IntRot rotation = thing.rotation;
		AdjustForRotation(ref center, ref size, rotation);
		int minX = center.x - (size.x - 1) / 2 - 1;
		int minZ = center.z - (size.z - 1) / 2 - 1;
		int maxX = minX + size.x + 1;
		int maxZ = minZ + size.z + 1;
		for (int i = minX; i <= maxX; i++)
		{
			for (int j = minZ; j <= maxZ; j++)
			{
				yield return new IntVec3(i, 0, j);
			}
		}
	}

	public static void AdjustForRotation(ref IntVec3 loc, ref IntVec2 size, IntRot rot)
	{
		if (rot.IsHorizontal)
		{
			int x = size.x;
			size.x = size.z;
			size.z = x;
		}
		switch (rot.AsInt)
		{
		case 0:
			break;
		case 1:
			if (size.z % 2 == 0)
			{
				loc.z--;
			}
			break;
		case 2:
			if (size.x % 2 == 0)
			{
				loc.x--;
			}
			if (size.z % 2 == 0)
			{
				loc.z--;
			}
			break;
		case 3:
			if (size.x % 2 == 0)
			{
				loc.x--;
			}
			break;
		}
	}

	public static IEnumerable<IntVec3> CellsOccupiedBy(Thing t)
	{
		if (t.def.size.x == 1 && t.def.size.z == 1)
		{
			yield return t.Position;
			yield break;
		}
		foreach (IntVec3 item in CellsOccupiedBy(t.Position, t.rotation, t.def.size))
		{
			yield return item;
		}
	}

	public static IEnumerable<IntVec3> CellsOccupiedBy(IntVec3 center, IntRot rotation, IntVec2 size)
	{
		AdjustForRotation(ref center, ref size, rotation);
		int minX = center.x - (size.x - 1) / 2;
		int minZ = center.z - (size.z - 1) / 2;
		int maxX = minX + size.x - 1;
		int maxZ = minZ + size.z - 1;
		for (int i = minX; i <= maxX; i++)
		{
			for (int j = minZ; j <= maxZ; j++)
			{
				yield return new IntVec3(i, 0, j);
			}
		}
	}

	public static IEnumerable<IntVec3> AdjacentSquaresCardinal(Thing t)
	{
		return AdjacentSquaresCardinal(t.Position, t.rotation, t.def.size);
	}

	public static IEnumerable<IntVec3> AdjacentSquaresCardinal(IntVec3 ThingCent, IntRot ThingRot, IntVec2 ThingSize)
	{
		AdjustForRotation(ref ThingCent, ref ThingSize, ThingRot);
		int minX = ThingCent.x - (ThingSize.x - 1) / 2 - 1;
		int minZ = ThingCent.z - (ThingSize.z - 1) / 2 - 1;
		int maxX = minX + ThingSize.x + 1;
		int maxZ = minZ + ThingSize.z + 1;
		for (int i = minX; i <= maxX; i++)
		{
			for (int j = minZ; j <= maxZ; j++)
			{
				if ((i == minX || i == maxX || j == minZ || j == maxZ) && (i != minX || j != minZ) && (i != minX || j != maxZ) && (i != maxX || j != maxZ) && (i != maxX || j != minZ))
				{
					yield return new IntVec3(i, 0, j);
				}
			}
		}
	}

	public static IEnumerable<IntVec3> AdjacentSquaresAlongEdge(IntVec3 thingCent, IntRot thingRot, IntVec2 thingSize, LinkDirections dir)
	{
		AdjustForRotation(ref thingCent, ref thingSize, thingRot);
		int minX = thingCent.x - (thingSize.x - 1) / 2 - 1;
		int minZ = thingCent.z - (thingSize.z - 1) / 2 - 1;
		int maxX = minX + thingSize.x + 1;
		int maxZ = minZ + thingSize.z + 1;
		if (dir == LinkDirections.Down)
		{
			for (int x2 = minX; x2 <= maxX; x2++)
			{
				yield return new IntVec3(x2, thingCent.y, minZ - 1);
			}
		}
		if (dir == LinkDirections.Up)
		{
			for (int x = minX; x <= maxX; x++)
			{
				yield return new IntVec3(x, thingCent.y, maxZ + 1);
			}
		}
		if (dir == LinkDirections.Left)
		{
			for (int z2 = minZ; z2 <= maxZ; z2++)
			{
				yield return new IntVec3(minX - 1, thingCent.y, z2);
			}
		}
		if (dir == LinkDirections.Right)
		{
			for (int z = minZ; z <= maxZ; z++)
			{
				yield return new IntVec3(maxX + 1, thingCent.y, z);
			}
		}
	}

	public static IEnumerable<IntVec3> AdjacentSquares8Way(TargetPack pack)
	{
		if (pack.HasThing)
		{
			return AdjacentSquares8Way(pack.Thing);
		}
		return pack.Loc.AdjacentSquares8Way();
	}

	public static IEnumerable<IntVec3> AdjacentSquares8Way(Thing t)
	{
		return AdjacentSquares8Way(t.Position, t.rotation, t.def.size);
	}

	public static IEnumerable<IntVec3> AdjacentSquares8Way(IntVec3 thingCenter, IntRot thingRot, IntVec2 thingSize)
	{
		AdjustForRotation(ref thingCenter, ref thingSize, thingRot);
		int minX = thingCenter.x - (thingSize.x - 1) / 2 - 1;
		int maxX = minX + thingSize.x + 1;
		int minZ = thingCenter.z - (thingSize.z - 1) / 2 - 1;
		int maxZ = minZ + thingSize.z + 1;
		IntVec3 cur = new IntVec3(minX - 1, 0, minZ);
		do
		{
			cur.x++;
			yield return cur;
		}
		while (cur.x < maxX);
		do
		{
			cur.z++;
			yield return cur;
		}
		while (cur.z < maxZ);
		do
		{
			cur.x--;
			yield return cur;
		}
		while (cur.x > minX);
		do
		{
			cur.z--;
			yield return cur;
		}
		while (cur.z > minZ + 1);
	}

	public static bool AdjacentTo8Way(this IntVec3 loc, Thing t)
	{
		return loc.AdjacentTo8Way(t.Position, t.rotation, t.def.size);
	}

	public static bool AdjacentTo8Way(this IntVec3 loc, IntVec3 ThingCent, IntRot ThingRot, IntVec2 ThingSize)
	{
		foreach (IntVec3 item in AdjacentSquares8Way(ThingCent, ThingRot, ThingSize))
		{
			if (item == loc)
			{
				return true;
			}
		}
		return false;
	}

	public static bool AdjacentTo8WayOrInside(this IntVec3 loc, Thing t)
	{
		return loc.AdjacentTo8WayOrInside(t.Position, t.rotation, t.def.size);
	}

	public static bool AdjacentTo8WayOrInside(this IntVec3 Loc, IntVec3 ThingCent, IntRot ThingRot, IntVec2 ThingSize)
	{
		AdjustForRotation(ref ThingCent, ref ThingSize, ThingRot);
		int num = ThingCent.x - (ThingSize.x - 1) / 2 - 1;
		int num2 = ThingCent.z - (ThingSize.z - 1) / 2 - 1;
		int num3 = num + ThingSize.x + 1;
		int num4 = num2 + ThingSize.z + 1;
		if (Loc.x >= num && Loc.x <= num3 && Loc.z >= num2 && Loc.z <= num4)
		{
			return true;
		}
		return false;
	}

	public static bool IsInside(this IntVec3 loc, Thing t)
	{
		return loc.IsInside(t.Position, t.rotation, t.def.size);
	}

	public static bool IsInside(this IntVec3 loc, IntVec3 center, IntRot rot, IntVec2 size)
	{
		AdjustForRotation(ref center, ref size, rot);
		int num = center.x - (size.x - 1) / 2;
		int num2 = center.z - (size.z - 1) / 2;
		int num3 = num + size.x;
		int num4 = num2 + size.z;
		if (loc.x >= num && loc.x <= num3 && loc.z >= num2 && loc.z <= num4)
		{
			return true;
		}
		return false;
	}
}
