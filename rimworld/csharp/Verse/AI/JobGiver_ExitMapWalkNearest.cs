namespace Verse.AI;

public class JobGiver_ExitMapWalkNearest : JobGiver_ExitMap
{
	public JobGiver_ExitMapWalkNearest()
	{
		moveSpeed = MoveSpeed.Jog;
	}

	protected override bool TryFindGoodExitDest(Pawn pawn, out IntVec3 spot)
	{
		return ExitUtility.TryFindClosestExitSpotTo(pawn.Position, out spot);
	}
}
