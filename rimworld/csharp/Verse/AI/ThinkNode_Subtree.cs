namespace Verse.AI;

public class ThinkNode_Subtree : ThinkNode
{
	public ThinkTreeDef treeDef;

	public override JobPackage TryIssueJobPackage(Pawn pawn)
	{
		return treeDef.thinkRoot.TryIssueJobPackage(pawn);
	}
}
