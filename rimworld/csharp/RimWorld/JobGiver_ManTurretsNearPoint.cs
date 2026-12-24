using System;
using RimWorld.SquadAI;
using Verse;
using Verse.AI;

namespace RimWorld;

internal class JobGiver_ManTurretsNearPoint : ThinkNode_JobGiver
{
	public float maxDistFromPoint = -1f;

	protected override Job TryGiveTerminalJob(Pawn pawn)
	{
		Predicate<Thing> validator = delegate(Thing t)
		{
			if (!t.def.hasInteractionSquare)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < t.def.comps.Count; i++)
			{
				if (t.def.comps[i].compClass == typeof(CompMannable))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
			return pawn.CanReserve(t, ReservationType.Use) ? true : false;
		};
		Thing thing = GenClosest.ClosestThingReachable(pawn.GetSquadBrain().curState.FlagLoc, ThingRequest.ForGroup(ThingRequestGroup.BuildingArtificial), PathMode.InteractionSquare, RegionTraverseParameters.For(pawn), maxDistFromPoint, validator);
		if (thing != null)
		{
			return new Job(JobDefOf.ManThing, thing);
		}
		return null;
	}
}
