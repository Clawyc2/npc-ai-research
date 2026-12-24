namespace Verse.AI;

public abstract class ThinkNode_JobGiver : ThinkNode
{
	protected abstract Job TryGiveTerminalJob(Pawn pawn);

	public override JobPackage TryIssueJobPackage(Pawn pawn)
	{
		Job job = TryGiveTerminalJob(pawn);
		if (job == null)
		{
			return null;
		}
		return new JobPackage(job, this);
	}
}
