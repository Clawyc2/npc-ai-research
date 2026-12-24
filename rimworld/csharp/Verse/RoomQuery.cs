namespace Verse;

public static class RoomQuery
{
	public static Room RoomAt(IntVec3 c)
	{
		if (!c.InBounds())
		{
			return null;
		}
		return Find.RegionGrid.GetValidRegionAt(c)?.Room;
	}

	public static Room RoomAtFast(IntVec3 c)
	{
		return Find.RegionGrid.GetValidRegionAt(c)?.Room;
	}
}
