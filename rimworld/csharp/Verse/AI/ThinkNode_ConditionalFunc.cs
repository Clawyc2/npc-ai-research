using System;

namespace Verse.AI;

public class ThinkNode_ConditionalFunc : ThinkNode_Priority
{
	public Func<bool> condition;

	public override JobPackage TryIssueJobPackage(Pawn pawn)
	{
		if (!condition())
		{
			return null;
		}
		return base.TryIssueJobPackage(pawn);
	}
}
