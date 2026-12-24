using Verse;
using Verse.AI;

namespace RimWorld;

public abstract class JobGiver_AIFightBase : ThinkNode_JobGiver
{
	private const int TicksToWaitAtDestinationMin = 800;

	private const int TicksToWaitAtDestinationMax = 1000;

	private const int TicksToMoveBeforeReevalMin = 150;

	private const int TicksToMoveBeforeReevalMax = 175;

	private const int PositionReThinkDelay = 100;

	protected abstract bool TryFindFightDestination(Pawn pawn, out IntVec3 dest);

	protected override Job TryGiveTerminalJob(Pawn pawn)
	{
		Thing enemyTarget = pawn.MindState.enemyTarget;
		if (pawn.equipment.primary == null)
		{
			return null;
		}
		if (enemyTarget == null)
		{
			return null;
		}
		bool flag = CoverUtility.CoverGiverSetAtFrom(pawn.Position, enemyTarget.Position).overallBlockChance > 0.01f;
		bool flag2 = pawn.Position.Standable();
		bool flag3 = pawn.equipment.primary.verb.CanHitTarget(new TargetPack(enemyTarget));
		if (flag && flag2 && flag3)
		{
			Job job = new Job(JobDefOf.Wait);
			job.TimeLimit = Rand.Range(800, 1001);
			return job;
		}
		if (!TryFindFightDestination(pawn, out var dest) || dest == pawn.Position)
		{
			Job job2 = new Job(JobDefOf.Wait);
			job2.TimeLimit = 100;
			return job2;
		}
		Find.PawnDestinationManager.ReserveDestinationFor(pawn, dest);
		Job job3 = new Job(JobDefOf.Goto, new TargetPack(dest));
		job3.TimeLimit = Rand.Range(150, 176);
		return job3;
	}
}
