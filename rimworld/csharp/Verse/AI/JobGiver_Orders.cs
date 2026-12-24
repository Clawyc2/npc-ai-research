using RimWorld;

namespace Verse.AI;

public class JobGiver_Orders : ThinkNode_JobGiver
{
	private Job queuedJob;

	protected override Job TryGiveTerminalJob(Pawn pawn)
	{
		if (queuedJob != null)
		{
			Job result = queuedJob;
			queuedJob = null;
			return result;
		}
		if (pawn.playerController != null && pawn.playerController.Drafted)
		{
			return new Job(JobDefOf.Wait, new TargetPack(pawn.Position));
		}
		return null;
	}

	public void QueueJob(Job newJob)
	{
		queuedJob = newJob;
	}
}
