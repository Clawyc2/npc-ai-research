using System;

namespace Verse.AI;

public class JobGiver_WanderHerd : JobGiver_Wander
{
	private const int MinDistToHumanoid = 15;

	public JobGiver_WanderHerd()
	{
		wanderRadius = 5f;
		ticksBetweenWandersRange = new IntRange(125, 200);
		wanderDestValidator = (Pawn pawn, IntVec3 loc) => WanderUtility.InSameRoom(pawn.Position, loc);
	}

	protected override IntVec3 GetWanderRoot(Pawn pawn)
	{
		Predicate<Thing> validator = delegate(Thing t)
		{
			if (((Pawn)t).RaceProps != pawn.RaceProps || t == pawn)
			{
				return false;
			}
			if (!WanderUtility.InSameRoom(pawn.Position, t.Position))
			{
				return false;
			}
			if (Rand.Value < 0.5f)
			{
				return false;
			}
			foreach (Pawn allPawn in Find.ListerPawns.AllPawns)
			{
				if (allPawn.RaceProps.humanoid && (allPawn.Position - t.Position).LengthHorizontalSquared < 225f)
				{
					return false;
				}
			}
			return true;
		};
		return GenClosest.ClosestThingReachable(pawn.Position, ThingRequest.ForGroup(ThingRequestGroup.Pawn), PathMode.OnSquare, RegionTraverseParameters.For(pawn), 35f, validator)?.Position ?? pawn.Position;
	}
}
