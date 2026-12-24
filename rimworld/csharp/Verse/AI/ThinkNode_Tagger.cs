namespace Verse.AI;

public class ThinkNode_Tagger : ThinkNode_Priority
{
	private JobTag tagToGive;

	public override JobPackage TryIssueJobPackage(Pawn pawn)
	{
		JobPackage jobPackage = base.TryIssueJobPackage(pawn);
		if (jobPackage != null)
		{
			pawn.MindState.lastJobTag = tagToGive;
		}
		return jobPackage;
	}
}
