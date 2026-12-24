using Verse;
using Verse.AI;

namespace RimWorld;

public class ThinkNode_ConditionalPrisoner : ThinkNode_Priority
{
	public override JobPackage TryIssueJobPackage(Pawn pawn)
	{
		if (!pawn.IsPrisonerOfColony)
		{
			return null;
		}
		return base.TryIssueJobPackage(pawn);
	}
}
