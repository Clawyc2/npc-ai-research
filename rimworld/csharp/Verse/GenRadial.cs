using System.Collections.Generic;

namespace Verse;

public static class GenRadial
{
	private const int RadialPatternCount = 10000;

	public static IntVec3[] ManualRadialPattern;

	public static IntVec3[] RadialPattern;

	private static float[] RadialPatternRadii;

	public static float MaxRadialPatternRadius => RadialPatternRadii[RadialPatternRadii.Length - 1];

	static GenRadial()
	{
		ManualRadialPattern = new IntVec3[49];
		RadialPattern = new IntVec3[10000];
		RadialPatternRadii = new float[10000];
		SetupManualRadialPattern();
		SetupRadialPattern();
	}

	private static void SetupManualRadialPattern()
	{
		ref IntVec3 reference = ref ManualRadialPattern[0];
		reference = new IntVec3(0, 0, 0);
		ref IntVec3 reference2 = ref ManualRadialPattern[1];
		reference2 = new IntVec3(0, 0, -1);
		ref IntVec3 reference3 = ref ManualRadialPattern[2];
		reference3 = new IntVec3(1, 0, 0);
		ref IntVec3 reference4 = ref ManualRadialPattern[3];
		reference4 = new IntVec3(0, 0, 1);
		ref IntVec3 reference5 = ref ManualRadialPattern[4];
		reference5 = new IntVec3(-1, 0, 0);
		ref IntVec3 reference6 = ref ManualRadialPattern[5];
		reference6 = new IntVec3(1, 0, -1);
		ref IntVec3 reference7 = ref ManualRadialPattern[6];
		reference7 = new IntVec3(1, 0, 1);
		ref IntVec3 reference8 = ref ManualRadialPattern[7];
		reference8 = new IntVec3(-1, 0, 1);
		ref IntVec3 reference9 = ref ManualRadialPattern[8];
		reference9 = new IntVec3(-1, 0, -1);
		ref IntVec3 reference10 = ref ManualRadialPattern[9];
		reference10 = new IntVec3(2, 0, 0);
		ref IntVec3 reference11 = ref ManualRadialPattern[10];
		reference11 = new IntVec3(-2, 0, 0);
		ref IntVec3 reference12 = ref ManualRadialPattern[11];
		reference12 = new IntVec3(0, 0, 2);
		ref IntVec3 reference13 = ref ManualRadialPattern[12];
		reference13 = new IntVec3(0, 0, -2);
		ref IntVec3 reference14 = ref ManualRadialPattern[13];
		reference14 = new IntVec3(2, 0, 1);
		ref IntVec3 reference15 = ref ManualRadialPattern[14];
		reference15 = new IntVec3(2, 0, -1);
		ref IntVec3 reference16 = ref ManualRadialPattern[15];
		reference16 = new IntVec3(-2, 0, 1);
		ref IntVec3 reference17 = ref ManualRadialPattern[16];
		reference17 = new IntVec3(-2, 0, -1);
		ref IntVec3 reference18 = ref ManualRadialPattern[17];
		reference18 = new IntVec3(-1, 0, 2);
		ref IntVec3 reference19 = ref ManualRadialPattern[18];
		reference19 = new IntVec3(1, 0, 2);
		ref IntVec3 reference20 = ref ManualRadialPattern[19];
		reference20 = new IntVec3(-1, 0, -2);
		ref IntVec3 reference21 = ref ManualRadialPattern[20];
		reference21 = new IntVec3(1, 0, -2);
		ref IntVec3 reference22 = ref ManualRadialPattern[21];
		reference22 = new IntVec3(2, 0, 2);
		ref IntVec3 reference23 = ref ManualRadialPattern[22];
		reference23 = new IntVec3(-2, 0, -2);
		ref IntVec3 reference24 = ref ManualRadialPattern[23];
		reference24 = new IntVec3(2, 0, -2);
		ref IntVec3 reference25 = ref ManualRadialPattern[24];
		reference25 = new IntVec3(-2, 0, 2);
		ref IntVec3 reference26 = ref ManualRadialPattern[25];
		reference26 = new IntVec3(3, 0, 0);
		ref IntVec3 reference27 = ref ManualRadialPattern[26];
		reference27 = new IntVec3(0, 0, 3);
		ref IntVec3 reference28 = ref ManualRadialPattern[27];
		reference28 = new IntVec3(-3, 0, 0);
		ref IntVec3 reference29 = ref ManualRadialPattern[28];
		reference29 = new IntVec3(0, 0, -3);
		ref IntVec3 reference30 = ref ManualRadialPattern[29];
		reference30 = new IntVec3(3, 0, 1);
		ref IntVec3 reference31 = ref ManualRadialPattern[30];
		reference31 = new IntVec3(-3, 0, -1);
		ref IntVec3 reference32 = ref ManualRadialPattern[31];
		reference32 = new IntVec3(1, 0, 3);
		ref IntVec3 reference33 = ref ManualRadialPattern[32];
		reference33 = new IntVec3(-1, 0, -3);
		ref IntVec3 reference34 = ref ManualRadialPattern[33];
		reference34 = new IntVec3(-3, 0, 1);
		ref IntVec3 reference35 = ref ManualRadialPattern[34];
		reference35 = new IntVec3(3, 0, -1);
		ref IntVec3 reference36 = ref ManualRadialPattern[35];
		reference36 = new IntVec3(-1, 0, 3);
		ref IntVec3 reference37 = ref ManualRadialPattern[36];
		reference37 = new IntVec3(1, 0, -3);
		ref IntVec3 reference38 = ref ManualRadialPattern[37];
		reference38 = new IntVec3(3, 0, 2);
		ref IntVec3 reference39 = ref ManualRadialPattern[38];
		reference39 = new IntVec3(-3, 0, -2);
		ref IntVec3 reference40 = ref ManualRadialPattern[39];
		reference40 = new IntVec3(2, 0, 3);
		ref IntVec3 reference41 = ref ManualRadialPattern[40];
		reference41 = new IntVec3(-2, 0, -3);
		ref IntVec3 reference42 = ref ManualRadialPattern[41];
		reference42 = new IntVec3(-3, 0, 2);
		ref IntVec3 reference43 = ref ManualRadialPattern[42];
		reference43 = new IntVec3(3, 0, -2);
		ref IntVec3 reference44 = ref ManualRadialPattern[43];
		reference44 = new IntVec3(-2, 0, 3);
		ref IntVec3 reference45 = ref ManualRadialPattern[44];
		reference45 = new IntVec3(2, 0, -3);
		ref IntVec3 reference46 = ref ManualRadialPattern[45];
		reference46 = new IntVec3(3, 0, 3);
		ref IntVec3 reference47 = ref ManualRadialPattern[46];
		reference47 = new IntVec3(3, 0, -3);
		ref IntVec3 reference48 = ref ManualRadialPattern[47];
		reference48 = new IntVec3(-3, 0, 3);
		ref IntVec3 reference49 = ref ManualRadialPattern[48];
		reference49 = new IntVec3(-3, 0, -3);
	}

	private static void SetupRadialPattern()
	{
		List<IntVec3> list = new List<IntVec3>();
		for (int i = -60; i < 60; i++)
		{
			for (int j = -60; j < 60; j++)
			{
				list.Add(new IntVec3(i, 0, j));
			}
		}
		list.Sort(delegate(IntVec3 A, IntVec3 B)
		{
			float lengthHorizontalSquared = A.LengthHorizontalSquared;
			float lengthHorizontalSquared2 = B.LengthHorizontalSquared;
			if (lengthHorizontalSquared < lengthHorizontalSquared2)
			{
				return -1;
			}
			return (lengthHorizontalSquared != lengthHorizontalSquared2) ? 1 : 0;
		});
		for (int k = 0; k < 10000; k++)
		{
			ref IntVec3 reference = ref RadialPattern[k];
			reference = list[k];
			RadialPatternRadii[k] = list[k].LengthHorizontal;
		}
	}

	public static int NumCellsToFillForRadius_ManualRadialPattern(int radius)
	{
		switch (radius)
		{
		case 0:
			return 1;
		case 1:
			return 9;
		case 2:
			return 21;
		case 3:
			return 37;
		default:
			Log.Error("NumSquares radius error");
			return 0;
		}
	}

	public static int NumCellsInRadius(float radius)
	{
		if (radius >= MaxRadialPatternRadius)
		{
			Log.Error("Not enough squares to get to radius " + radius + ". Max is " + MaxRadialPatternRadius);
			return 10000;
		}
		float num = radius + float.Epsilon;
		for (int i = 0; i < 10000; i++)
		{
			if (RadialPatternRadii[i] > num)
			{
				return i;
			}
		}
		return 10000;
	}

	public static float RadiusOfNumCells(int numCells)
	{
		return RadialPatternRadii[numCells];
	}

	public static IEnumerable<IntVec3> RadialPatternInRadius(float radius)
	{
		int numSquares = NumCellsInRadius(radius);
		for (int i = 0; i < numSquares; i++)
		{
			yield return RadialPattern[i];
		}
	}

	public static IEnumerable<IntVec3> RadialCellsAround(IntVec3 center, float radius, bool useCenter)
	{
		int numSquares = NumCellsInRadius(radius);
		for (int i = ((!useCenter) ? 1 : 0); i < numSquares; i++)
		{
			yield return RadialPattern[i] + center;
		}
	}

	public static IEnumerable<Thing> RadialDistinctThingsAround(IntVec3 center, float radius, bool useCenter)
	{
		int numSquares = NumCellsInRadius(radius);
		ThingGrid grids = Find.ThingGrid;
		HashSet<Thing> returnedThings = new HashSet<Thing>();
		for (int i = ((!useCenter) ? 1 : 0); i < numSquares; i++)
		{
			IntVec3 sq = RadialPattern[i] + center;
			foreach (Thing t in grids.ThingsAt(sq))
			{
				if (t.def.size.x > 1 && t.def.size.z > 1)
				{
					if (returnedThings.Contains(t))
					{
						continue;
					}
					returnedThings.Add(t);
				}
				yield return t;
			}
		}
	}
}
