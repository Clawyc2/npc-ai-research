using RimWorld;

namespace Verse.AI;

public abstract class JobGiver_ExitMap : ThinkNode_JobGiver
{
	protected MoveSpeed moveSpeed = MoveSpeed.Jog;

	public int jobMaxDuration = int.MaxValue;

	protected override Job TryGiveTerminalJob(Pawn pawn)
	{
		if (!TryFindGoodExitDest(pawn, out var dest))
		{
			return null;
		}
		Job job = new Job(JobDefOf.Goto, new TargetPack(dest));
		job.exitMapOnArrival = true;
		job.moveSpeed = moveSpeed;
		job.maxDuration = jobMaxDuration;
		return job;
	}

	protected abstract bool TryFindGoodExitDest(Pawn pawn, out IntVec3 dest);
}
