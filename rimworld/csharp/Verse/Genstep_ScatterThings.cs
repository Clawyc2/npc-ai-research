using System.Collections.Generic;
using RimWorld;

namespace Verse;

public class Genstep_ScatterThings : Genstep_Scatterer
{
	public int clearSpaceSize;

	public List<ThingDef> thingDefs = new List<ThingDef>();

	public IntRange stackCountRange = IntRange.one;

	public TerrainAffordance neededSurfaceType;

	protected ThingDef RandomThingDefToScatter => thingDefs.RandomListElement();

	protected override void ScatterAt(IntVec3 loc)
	{
		if (clearSpaceSize > 0)
		{
			foreach (IntVec3 item in GridShapeMaker.IrregularLump(loc, clearSpaceSize))
			{
				item.GetBuilding()?.Destroy();
			}
		}
		TrySpawnThingNear(loc);
	}

	protected Thing TrySpawnThingNear(IntVec3 loc)
	{
		ThingDef randomThingDefToScatter = RandomThingDefToScatter;
		if (randomThingDefToScatter == null)
		{
			Log.Error(string.Concat("No defs to scatter for ", GetType(), "."));
			return null;
		}
		IntRot rotation = ((!randomThingDefToScatter.rotatable) ? IntRot.north : IntRot.random);
		if (neededSurfaceType != 0)
		{
			foreach (IntVec3 item in GenAdj.CellsOccupiedBy(loc, rotation, randomThingDefToScatter.size))
			{
				if (!item.SupportsStructureType(neededSurfaceType))
				{
					return null;
				}
			}
		}
		Thing thing = ThingMaker.MakeThing(randomThingDefToScatter);
		thing.rotation = rotation;
		GenPlace.TryPlaceThing(thing, loc, ThingPlaceMode.Near);
		thing.stackCount = stackCountRange.RandomInRange;
		return thing;
	}
}
