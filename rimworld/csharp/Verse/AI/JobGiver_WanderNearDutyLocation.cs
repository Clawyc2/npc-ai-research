namespace Verse.AI;

public class JobGiver_WanderNearDutyLocation : JobGiver_Wander
{
	public JobGiver_WanderNearDutyLocation()
	{
		wanderRadius = 7f;
		ticksBetweenWandersRange = new IntRange(125, 200);
	}

	protected override IntVec3 GetWanderRoot(Pawn pawn)
	{
		for (int i = 0; i < 100; i++)
		{
			IntVec3 intVec = pawn.MindState.duty.location + GenRadial.RadialPattern[i];
			if (intVec.Walkable())
			{
				if (!pawn.CanReach(intVec, PathMode.OnSquare))
				{
					return pawn.Position;
				}
				return intVec;
			}
		}
		Log.Error(string.Concat(pawn, " has buried duty location at ", pawn.MindState.duty.location));
		return pawn.MindState.duty.location;
	}
}
