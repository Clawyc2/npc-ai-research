namespace Verse.AI;

public class JobGiver_ExitMapWalkRandom : JobGiver_ExitMap
{
	public JobGiver_ExitMapWalkRandom()
	{
		moveSpeed = MoveSpeed.Walk;
	}

	protected override bool TryFindGoodExitDest(Pawn pawn, out IntVec3 spot)
	{
		int num = 0;
		IntVec3 intVec;
		do
		{
			num++;
			if (num > 40)
			{
				spot = pawn.Position;
				return false;
			}
			intVec = GenCellFinder.RandomCell();
			int num2 = Rand.RangeInclusive(0, 3);
			if (num2 == 0)
			{
				intVec.x = 0;
			}
			if (num2 == 1)
			{
				intVec.x = Find.Map.Size.x - 1;
			}
			if (num2 == 2)
			{
				intVec.z = 0;
			}
			if (num2 == 3)
			{
				intVec.z = Find.Map.Size.z - 1;
			}
		}
		while (!intVec.Standable() || !pawn.CanReach(intVec, PathMode.OnSquare));
		spot = intVec;
		return true;
	}
}
