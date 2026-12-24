using Verse;

namespace RimWorld;

public static class GenThing
{
	public static bool TryDropAndSetForbidden(Thing th, IntVec3 pos, ThingPlaceMode mode, out Thing resultingThing, bool forbidden)
	{
		if (GenDrop.TryDropSpawn(th, pos, ThingPlaceMode.Near, out resultingThing) && resultingThing != null)
		{
			TrySetForbidden(resultingThing, forbidden);
			return true;
		}
		resultingThing = null;
		return false;
	}

	public static void TrySetForbidden(Thing th, bool forbid)
	{
		if (th is ThingWithComponents thingWithComponents)
		{
			CompForbiddable comp = thingWithComponents.GetComp<CompForbiddable>();
			if (comp != null)
			{
				comp.forbidden = forbid;
			}
		}
	}
}
