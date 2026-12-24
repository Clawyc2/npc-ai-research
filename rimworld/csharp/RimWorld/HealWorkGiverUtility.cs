using System;
using Verse;
using Verse.AI;

namespace RimWorld;

public static class HealWorkGiverUtility
{
	public static Thing GetClosestMedicine(Pawn pawn, Pawn injured)
	{
		Predicate<Thing> predicate = (Thing x) => (!x.IsForbidden(pawn.Faction) && pawn.AwareOf(x) && pawn.CanReserve(x, ReservationType.Total)) ? true : false;
		ThingRequest thingReq = ThingRequest.ForDef(ThingDefOf.Medicine);
		Predicate<Thing> validator = predicate;
		return GenClosest.ClosestThingReachable(injured.Position, thingReq, PathMode.ClosestTouch, RegionTraverseParameters.For(pawn), 9999f, validator);
	}
}
