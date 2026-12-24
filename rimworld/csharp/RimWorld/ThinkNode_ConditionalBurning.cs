using Verse;
using Verse.AI;

namespace RimWorld;

public class ThinkNode_ConditionalBurning : ThinkNode_Priority
{
	public override JobPackage TryIssueJobPackage(Pawn pawn)
	{
		if (!pawn.HasAttachment(EntityType.Fire))
		{
			return null;
		}
		return base.TryIssueJobPackage(pawn);
	}
}
