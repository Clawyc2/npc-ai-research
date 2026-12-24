namespace Verse.AI;

public class JobGiver_JobQueue : ThinkNode_JobGiver
{
	protected override Job TryGiveTerminalJob(Pawn pawn)
	{
		if (pawn.playerController.jobQueue.Count == 0)
		{
			return null;
		}
		return pawn.playerController.jobQueue.Dequeue();
	}
}
