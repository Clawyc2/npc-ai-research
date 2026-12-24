namespace Verse.AI;

public class JobGiver_WanderNearFallbackLocation : JobGiver_Wander
{
	public JobGiver_WanderNearFallbackLocation()
	{
		wanderRadius = 7f;
		ticksBetweenWandersRange = new IntRange(125, 200);
	}

	protected override IntVec3 GetWanderRoot(Pawn pawn)
	{
		for (int i = 0; i < 100; i++)
		{
			IntVec3 intVec = pawn.MindState.duty.fallbackLocation + GenRadial.RadialPattern[i];
			if (intVec.Walkable())
			{
				return intVec;
			}
		}
		Log.Error(string.Concat(pawn, " has buried duty fallbackLocation at ", pawn.MindState.duty.fallbackLocation));
		return pawn.MindState.duty.fallbackLocation;
	}
}
