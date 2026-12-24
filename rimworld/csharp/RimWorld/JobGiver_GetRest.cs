using Verse;
using Verse.AI;

namespace RimWorld;

public class JobGiver_GetRest : ThinkNode_JobGiver
{
	protected override Job TryGiveTerminalJob(Pawn pawn)
	{
		Building_Bed building_Bed = RestUtility.FindBedFor(pawn);
		if (building_Bed != null)
		{
			if (building_Bed != null && building_Bed.owner != pawn && !building_Bed.Medical)
			{
				pawn.ownership.ClaimBed(building_Bed);
			}
			return new Job(JobDefOf.Sleep, pawn.ownership.ownedBed);
		}
		if (pawn.rest.Rest.CurFatigueLevel == FatigueLevel.Exhausted)
		{
			IntVec3 intVec = GenCellFinder.RandomStandableClosewalkCellNear(pawn.Position, 6);
			return new Job(JobDefOf.Sleep, intVec);
		}
		return null;
	}
}
