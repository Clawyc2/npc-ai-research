using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.AI;

namespace RimWorld;

public static class GenConstructUtility
{
	public static bool CanConstruct(Thing t, Pawn p)
	{
		if (t is Blueprint blueprint && blueprint.BlockingThingExcept(p) != null)
		{
			return false;
		}
		if (!p.CanReserveAndReach(t, ReservationType.Total, PathMode.Touch))
		{
			return false;
		}
		if (t.IsBurning())
		{
			return false;
		}
		return true;
	}

	public static int AmountNeededByOf(Constructible c, ThingDef resDef)
	{
		foreach (ThingAmount item in c.NeededResources())
		{
			if (item.thingDef == resDef)
			{
				return item.count;
			}
		}
		return 0;
	}

	public static void DoDeconstruct(Thing t)
	{
		if (t is Building building)
		{
			building.Destroy(DestroyMode.Deconstruct);
			return;
		}
		Log.Error("Deconstructing non-building " + t);
		t.Destroy();
	}

	public static IEnumerable<ThingDef> MissingNeededResources(Constructible c)
	{
		Constructible c2 = default(Constructible);
		foreach (ThingAmount needed in c.NeededResources())
		{
			Thing resource = (from x in Find.ListerThings.ThingsOfDef(needed.thingDef)
				where !x.IsForbidden(((Thing)c2).Faction)
				select x).FirstOrDefault();
			Thing carriedResource = Find.ListerPawns.FreeColonists.Where((Pawn x) => x.carryHands.CarriedThing != null && x.carryHands.CarriedThing.def == needed.thingDef).FirstOrDefault();
			if (resource == null && carriedResource == null)
			{
				yield return needed.thingDef;
			}
		}
	}
}
