namespace Verse;

public abstract class PlacementRestricter
{
	public abstract AcceptanceReport CanPlaceWithRestriction(EntityDef checkingDef, IntVec3 loc, IntRot rot);
}
