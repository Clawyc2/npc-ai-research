namespace Verse.AI;

public class JobGiver_WanderCurrentRoom : JobGiver_Wander
{
	public JobGiver_WanderCurrentRoom()
	{
		wanderRadius = 7f;
		ticksBetweenWandersRange = new IntRange(125, 200);
		moveSpeed = MoveSpeed.Amble;
		wanderDestValidator = (Pawn pawn, IntVec3 loc) => WanderUtility.InSameRoom(pawn.Position, loc);
	}

	protected override IntVec3 GetWanderRoot(Pawn pawn)
	{
		return pawn.Position;
	}
}
