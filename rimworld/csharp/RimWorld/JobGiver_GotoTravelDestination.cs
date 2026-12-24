using Verse;
using Verse.AI;

namespace RimWorld;

public class JobGiver_GotoTravelDestination : ThinkNode_JobGiver
{
	private MoveSpeed moveSpeed = MoveSpeed.Walk;

	protected override Job TryGiveTerminalJob(Pawn pawn)
	{
		IntVec3 location = pawn.MindState.duty.location;
		if (!pawn.CanReach(location, PathMode.OnSquare))
		{
			return null;
		}
		IntVec3 loc = GenCellFinder.RandomStandableClosewalkCellNear(location, 6);
		Job job = new Job(JobDefOf.Goto, new TargetPack(loc));
		job.moveSpeed = moveSpeed;
		return job;
	}
}
