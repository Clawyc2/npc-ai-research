using RimWorld;

namespace Verse.AI;

public class JobGiver_IdleError : ThinkNode_JobGiver
{
	private const int WaitTime = 100;

	protected override Job TryGiveTerminalJob(Pawn pawn)
	{
		Log.Warning(string.Concat(pawn, " issued IdleError wait job. The behavior tree should never get here."));
		Job job = new Job(JobDefOf.Wait);
		job.TimeLimit = 100;
		return job;
	}
}
