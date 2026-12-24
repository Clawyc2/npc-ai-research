using Verse;

namespace RimWorld;

public class PlacementRestricter_HeadOnShipBeam : PlacementRestricter
{
	public override AcceptanceReport CanPlaceWithRestriction(EntityDef checkingDef, IntVec3 loc, IntRot rot)
	{
		IntVec3 intVec = loc + rot.FacingSquare * -1;
		if (!intVec.InBounds())
		{
			return false;
		}
		Building building = intVec.GetBuilding();
		if (building == null || building.def != ThingDefOf.Ship_Beam)
		{
			return "MustPlaceHeadOnShipBeam".Translate();
		}
		return true;
	}
}
