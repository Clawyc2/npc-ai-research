namespace Verse.AI;

public static class WanderUtility
{
	public static bool InSameRoom(IntVec3 locA, IntVec3 locB)
	{
		Room room = locA.GetRoom();
		if (room == null)
		{
			return true;
		}
		return room == locB.GetRoom();
	}
}
