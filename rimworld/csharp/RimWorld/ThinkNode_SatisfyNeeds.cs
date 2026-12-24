using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class ThinkNode_SatisfyNeeds : ThinkNode
{
	public float maxDistToSquadFlag = -1f;

	private JobGiver_GetFood giverGetFood = new JobGiver_GetFood();

	private JobGiver_GetRest giverGetRest = new JobGiver_GetRest();

	private List<StatusLevel> statuses = new List<StatusLevel>();

	public override void PostLoad()
	{
		subNodes.Add(giverGetFood);
		subNodes.Add(giverGetRest);
	}

	public override JobPackage TryIssueJobPackage(Pawn pawn)
	{
		statuses.Clear();
		if (pawn.food != null && pawn.food.Food.ShouldTrySatisfy)
		{
			statuses.Add(pawn.food.Food);
		}
		if (pawn.rest != null && pawn.rest.Rest.ShouldTrySatisfy)
		{
			if (pawn.food != null && pawn.rest.Rest.CurLevel < pawn.food.Food.CurLevel)
			{
				statuses.Insert(0, pawn.rest.Rest);
			}
			else
			{
				statuses.Add(pawn.rest.Rest);
			}
		}
		for (int i = 0; i < statuses.Count; i++)
		{
			JobPackage jobPackage = null;
			if (statuses[i] is StatusLevel_Food)
			{
				jobPackage = giverGetFood.TryIssueJobPackage(pawn);
			}
			else if (statuses[i] is StatusLevel_Rest)
			{
				jobPackage = giverGetRest.TryIssueJobPackage(pawn);
			}
			if (jobPackage == null)
			{
				continue;
			}
			if (maxDistToSquadFlag > 0f)
			{
				float lengthHorizontalSquared = (pawn.Position - jobPackage.job.targetA.Loc).LengthHorizontalSquared;
				if (lengthHorizontalSquared > maxDistToSquadFlag * maxDistToSquadFlag)
				{
					return null;
				}
			}
			return jobPackage;
		}
		return null;
	}
}
