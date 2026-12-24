namespace Verse.AI;

public class ThinkNode_ConditionalSanityState : ThinkNode_Priority
{
	private SanityState sanityState;

	public override JobPackage TryIssueJobPackage(Pawn pawn)
	{
		if (pawn.MindState.Sanity != sanityState)
		{
			return null;
		}
		return base.TryIssueJobPackage(pawn);
	}
}
