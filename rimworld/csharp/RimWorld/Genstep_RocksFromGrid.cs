using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class Genstep_RocksFromGrid : Genstep
{
	private class RoofThreshold
	{
		public RoofDef roofDef;

		public float minGridVal;
	}

	public string gridName;

	public override void Generate()
	{
		float num = 0.7f;
		List<RoofThreshold> list = new List<RoofThreshold>();
		RoofThreshold roofThreshold = new RoofThreshold();
		roofThreshold.roofDef = DefDatabase<RoofDef>.GetNamed("RoofRockThick");
		roofThreshold.minGridVal = num * 1.14f;
		list.Add(roofThreshold);
		RoofThreshold roofThreshold2 = new RoofThreshold();
		roofThreshold2.roofDef = DefDatabase<RoofDef>.GetNamed("RoofRockThin");
		roofThreshold2.minGridVal = num * 1.04f;
		list.Add(roofThreshold2);
		MapGenFloatGrid mapGenFloatGrid = MapGenerator.FloatGridNamed(gridName);
		foreach (IntVec3 allCell in Find.Map.AllCells)
		{
			float num2 = mapGenFloatGrid[allCell];
			if (!(num2 > num))
			{
				continue;
			}
			GenSpawn.Spawn(ThingDefOf.Rock, allCell);
			for (int i = 0; i < list.Count; i++)
			{
				if (num2 > list[i].minGridVal)
				{
					Find.RoofGrid.SetRoof(allCell, list[i].roofDef);
					break;
				}
			}
		}
	}
}
