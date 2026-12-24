using Verse;

namespace RimWorld;

public class PlacementRestricter_OnSteamGeyser : PlacementRestricter
{
	public override AcceptanceReport CanPlaceWithRestriction(EntityDef checkingDef, IntVec3 loc, IntRot rot)
	{
		Thing thing = Find.ThingGrid.ThingAt(loc, EntityType.SteamGeyser);
		if (thing == null || thing.Position != loc)
		{
			return "MustPlaceOnSteamGeyser".Translate();
		}
		return true;
	}
}
