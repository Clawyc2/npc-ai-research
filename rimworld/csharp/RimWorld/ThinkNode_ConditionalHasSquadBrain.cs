using RimWorld.SquadAI;
using Verse;
using Verse.AI;

namespace RimWorld;

public class ThinkNode_ConditionalHasSquadBrain : ThinkNode_Priority
{
	public override JobPackage TryIssueJobPackage(Pawn pawn)
	{
		if (pawn.GetSquadBrain() == null)
		{
			return null;
		}
		return base.TryIssueJobPackage(pawn);
	}
}
