using Verse;

namespace RimWorld;

public class Genstep_ScatterMinerals : Genstep_ScatterThings
{
	public int chunkSize;

	protected override bool CanScatterAt(IntVec3 tryLoc)
	{
		foreach (IntVec3 usedSpot in usedSpots)
		{
			if ((usedSpot - tryLoc).LengthHorizontal < minSpacing)
			{
				return false;
			}
		}
		if (Find.ThingGrid.ThingAt(tryLoc, EntityType.Rock) == null)
		{
			return false;
		}
		return true;
	}

	protected override void ScatterAt(IntVec3 loc)
	{
		ThingDef randomThingDefToScatter = base.RandomThingDefToScatter;
		foreach (IntVec3 item in GridShapeMaker.IrregularLump(loc, chunkSize))
		{
			GenSpawn.Spawn(randomThingDefToScatter, item);
		}
	}
}
