using UnityEngine;

namespace Verse;

public class Genstep_TerrainPatches : Genstep
{
	public TerrainDef terrainDef;

	public FloatRange patchesPer10kCellsRange;

	public FloatRange patchSizeRange;

	public override void Generate()
	{
		int num = Mathf.RoundToInt((float)Find.Map.Area / 10000f * patchesPer10kCellsRange.RandomInRange);
		for (int i = 0; i < num; i++)
		{
			float randomInRange = patchSizeRange.RandomInRange;
			IntVec3 intVec = GenCellFinder.RandomCell();
			foreach (IntVec3 item in GenRadial.RadialPatternInRadius(randomInRange / 2f))
			{
				IntVec3 intVec2 = intVec + item;
				if (intVec2.InBounds())
				{
					Find.TerrainGrid.SetTerrain(intVec2, terrainDef);
				}
			}
		}
	}
}
