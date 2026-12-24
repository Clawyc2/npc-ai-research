namespace Verse.AI;

public static class ExitUtility
{
	public static bool TryFindClosestExitSpotTo(IntVec3 loc, out IntVec3 spot)
	{
		int num = 0;
		int num2 = 0;
		IntVec3 intVec;
		while (true)
		{
			num2++;
			if (num2 > 30)
			{
				spot = loc;
				return false;
			}
			IntVec3 foundSq;
			bool flag = GenCellFinder.TryFindRandomMapCellNearWith(loc, num, null, out foundSq);
			num += 4;
			if (flag)
			{
				int num3 = foundSq.x;
				intVec = new IntVec3(0, 0, foundSq.z);
				if (Find.Map.Size.z - foundSq.z < num3)
				{
					num3 = Find.Map.Size.z - foundSq.z;
					intVec = new IntVec3(foundSq.x, 0, Find.Map.Size.z - 1);
				}
				if (Find.Map.Size.x - foundSq.x < num3)
				{
					num3 = Find.Map.Size.x - foundSq.x;
					intVec = new IntVec3(Find.Map.Size.x - 1, 0, foundSq.z);
				}
				if (foundSq.z < num3)
				{
					intVec = new IntVec3(foundSq.x, 0, 0);
				}
				if (intVec.Standable() && loc.CanReach(new TargetPack(intVec), PathMode.OnSquare, RegionTraverseParameters.For(TraverseMode.PassDoors)))
				{
					break;
				}
			}
		}
		spot = intVec;
		return true;
	}
}
