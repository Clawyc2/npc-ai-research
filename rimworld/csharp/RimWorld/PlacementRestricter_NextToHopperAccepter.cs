using Verse;

namespace RimWorld;

public class PlacementRestricter_NextToHopperAccepter : PlacementRestricter
{
	public override AcceptanceReport CanPlaceWithRestriction(EntityDef checkingDef, IntVec3 loc, IntRot rot)
	{
		foreach (IntVec3 item in loc.AdjacentSquaresCardinalInBounds())
		{
			foreach (Thing item2 in Find.ThingGrid.ThingsAt(item))
			{
				if (!(GenSpawn.BuiltDefOf(item2.def) is ThingDef thingDef) || thingDef.building == null || !thingDef.building.wantsHopperAdjacent)
				{
					continue;
				}
				return true;
			}
		}
		return "MustPlaceNextToHopperAccepter".Translate();
	}
}
