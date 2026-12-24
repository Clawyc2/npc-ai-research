using System;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobGiver_Psychotic : ThinkNode_JobGiver
{
	private const float MaxAttackDistance_Humanoid = 15f;

	private const float WaitChance = 0.5f;

	private const int WaitTicks = 90;

	private const int MinMeleeChaseTicks = 420;

	private const int MaxMeleeChaseTicks = 900;

	protected override Job TryGiveTerminalJob(Pawn pawn)
	{
		if (Rand.Value < 0.5f)
		{
			Job job = new Job(JobDefOf.Wait);
			job.TimeLimit = 90;
			return job;
		}
		Predicate<Thing> validator = delegate(Thing t)
		{
			if (t == pawn)
			{
				return false;
			}
			Pawn pawn3 = t as Pawn;
			if (pawn3.Incapacitated)
			{
				return false;
			}
			if (!t.SpawnedInWorld)
			{
				return false;
			}
			return (pawn.RaceProps.humanoid || pawn3.RaceProps.humanoid) ? true : false;
		};
		float maxDistance = ((!pawn.RaceProps.humanoid) ? 9999f : 15f);
		Pawn pawn2 = (Pawn)GenClosest.ClosestThingReachable(pawn.Position, ThingRequest.ForGroup(ThingRequestGroup.Pawn), PathMode.OnSquare, RegionTraverseParameters.For(pawn), maxDistance, validator);
		if (pawn2 != null)
		{
			Job job2 = new Job(JobDefOf.AttackMelee, pawn2);
			job2.maxNumMeleeAttacks = 1;
			job2.TimeLimit = Rand.Range(420, 900);
			return job2;
		}
		return null;
	}
}
