using System;
using RimWorld.SquadAI;
using Verse;
using Verse.AI;

namespace RimWorld;

internal class JobGiver_FightFiresNearPoint : ThinkNode_JobGiver
{
	public float maxDistFromPoint = -1f;

	protected override Job TryGiveTerminalJob(Pawn pawn)
	{
		Predicate<Thing> validator = delegate(Thing t)
		{
			if (((AttachableThing)t).parent is Pawn)
			{
				return false;
			}
			return pawn.CanReserve(t, ReservationType.Total) ? true : false;
		};
		Thing thing = GenClosest.ClosestThingReachable(pawn.GetSquadBrain().curState.FlagLoc, ThingRequest.ForDef(ThingDefOf.Fire), PathMode.Touch, RegionTraverseParameters.For(pawn), maxDistFromPoint, validator);
		if (thing != null)
		{
			return new Job(JobDefOf.BeatFire, thing);
		}
		return null;
	}
}
