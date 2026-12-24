namespace Verse.AI;

public class ThinkNode_ConditionalNoTarget : ThinkNode_Priority
{
	public override JobPackage TryIssueJobPackage(Pawn pawn)
	{
		if (pawn.MindState.enemyTarget != null)
		{
			return null;
		}
		return base.TryIssueJobPackage(pawn);
	}
}
