using Verse;

namespace RimWorld;

public class PlacementRestricter_NotUnderRoof : PlacementRestricter
{
	public override AcceptanceReport CanPlaceWithRestriction(EntityDef checkingDef, IntVec3 loc, IntRot rot)
	{
		if (Find.RoofGrid.Roofed(loc))
		{
			return new AcceptanceReport("MustPlaceUnroofed".Translate());
		}
		return true;
	}
}
