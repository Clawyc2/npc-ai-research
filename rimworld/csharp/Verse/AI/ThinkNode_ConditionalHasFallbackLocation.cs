namespace Verse.AI;

public class ThinkNode_ConditionalHasFallbackLocation : ThinkNode_Priority
{
	public override JobPackage TryIssueJobPackage(Pawn pawn)
	{
		if (pawn.MindState.duty == null || !pawn.MindState.duty.fallbackLocation.IsValid)
		{
			return null;
		}
		return base.TryIssueJobPackage(pawn);
	}
}
