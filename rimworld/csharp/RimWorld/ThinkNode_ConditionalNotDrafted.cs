using Verse;
using Verse.AI;

namespace RimWorld;

public class ThinkNode_ConditionalNotDrafted : ThinkNode_Priority
{
	public override JobPackage TryIssueJobPackage(Pawn pawn)
	{
		if (pawn.playerController != null && pawn.playerController.Drafted)
		{
			return null;
		}
		return base.TryIssueJobPackage(pawn);
	}
}
