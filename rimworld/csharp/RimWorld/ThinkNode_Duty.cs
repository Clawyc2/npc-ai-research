using System.Collections.Generic;
using RimWorld.SquadAI;
using Verse;
using Verse.AI;

namespace RimWorld;

public class ThinkNode_Duty : ThinkNode
{
	public Dictionary<DutyType, ThinkNode> dutyNodes = new Dictionary<DutyType, ThinkNode>();

	public override JobPackage TryIssueJobPackage(Pawn pawn)
	{
		if (pawn.GetSquadBrain() == null)
		{
			Log.Error(string.Concat(pawn, " doing ThinkNode_Duty with no SquadBrain."));
			return null;
		}
		if (pawn.MindState.duty == null)
		{
			Log.Error(string.Concat(pawn, " doing ThinkNode_Duty with no duty."));
			return null;
		}
		if (dutyNodes.TryGetValue(pawn.MindState.duty.type, out var value))
		{
			return value.TryIssueJobPackage(pawn);
		}
		return null;
	}

	public override void PostLoad()
	{
		foreach (ThinkNode value in dutyNodes.Values)
		{
			subNodes.Add(value);
		}
	}
}
