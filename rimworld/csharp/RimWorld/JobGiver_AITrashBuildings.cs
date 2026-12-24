using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobGiver_AITrashBuildings : ThinkNode_JobGiver
{
	public float searchRadius = 99999f;

	protected override Job TryGiveTerminalJob(Pawn pawn)
	{
		int num = 0;
		List<Building> allBuildingsColonist = Find.ListerBuildings.allBuildingsColonist;
		int count = allBuildingsColonist.Count;
		if (count == 0)
		{
			return null;
		}
		float num2 = searchRadius * searchRadius;
		Building building;
		do
		{
			int index = Rand.Range(0, count);
			building = allBuildingsColonist[index];
			num++;
			if (num > 75)
			{
				return null;
			}
		}
		while (!BuildingTrashUtility.IsGoodTrashTargetFor(building, pawn) || (searchRadius < 9999f && (building.Position - pawn.Position).LengthHorizontalSquared > num2));
		return BuildingTrashUtility.AttackJobOnFor(building, pawn);
	}
}
