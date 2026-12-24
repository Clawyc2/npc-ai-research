using System;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobGiver_Kidnap : ThinkNode_JobGiver
{
	public const float SquadBrainStateChangeSearchRadius = 8f;

	private const float VictimSearchRadius = 20f;

	protected override Job TryGiveTerminalJob(Pawn pawn)
	{
		if (!ExitUtility.TryFindClosestExitSpotTo(pawn.Position, out var spot))
		{
			return null;
		}
		Pawn pawn2 = ClosestKidnapVictim(pawn, 20f);
		if (pawn2 != null)
		{
			Job job = new Job(JobDefOf.Kidnap);
			job.targetA = pawn2;
			job.targetB = spot;
			job.maxNumToCarry = 1;
			return job;
		}
		return null;
	}

	public static Pawn ClosestKidnapVictim(Pawn kidnapper, float searchRadius, bool wantHealthyVictim = false)
	{
		Predicate<Thing> validator = delegate(Thing t)
		{
			Pawn pawn = t as Pawn;
			if (!pawn.Incapacitated)
			{
				return false;
			}
			if (!pawn.RaceProps.humanoid)
			{
				return false;
			}
			if (pawn.health < ((!wantHealthyVictim) ? 3 : 8))
			{
				return false;
			}
			if (!pawn.Faction.IsHostileToward(kidnapper.Faction))
			{
				return false;
			}
			return kidnapper.CanReserve(pawn, ReservationType.Total) ? true : false;
		};
		return (Pawn)GenClosest.ClosestThingReachable(kidnapper.Position, ThingRequest.ForGroup(ThingRequestGroup.Pawn), PathMode.OnSquare, RegionTraverseParameters.For(kidnapper), searchRadius, validator);
	}
}
