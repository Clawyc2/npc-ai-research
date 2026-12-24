using System;
using Verse;

namespace RimWorld;

public static class MapGenerator_FindPlayerStartSpot
{
	public static void Generate()
	{
		int debug_numStand = 0;
		int debug_numRoom = 0;
		int debug_numTouch = 0;
		Predicate<IntVec3> validator = delegate(IntVec3 c)
		{
			if (!c.Standable())
			{
				debug_numStand++;
				return false;
			}
			Room room = c.GetRoom();
			if (room == null)
			{
				debug_numRoom++;
				return false;
			}
			if (!room.TouchesMapEdge)
			{
				debug_numTouch++;
				return false;
			}
			return true;
		};
		IntVec3 loc = IntVec3.Invalid;
		bool flag = false;
		int num;
		for (num = 7; num > 2; num--)
		{
			int num2 = Find.Map.Size.x / num;
			int minEdgeDistance = (Find.Map.Size.x - num2) / 2;
			if (GenCellFinder.TryFindRandomNotEdgeCellWith(minEdgeDistance, validator, out loc))
			{
				flag = true;
				break;
			}
		}
		if (num <= 4 && Prefs.DevMode)
		{
			Log.Warning("Bad player start spot.");
			Log.Message(" i=" + num + ", numStand=" + debug_numStand + ", numRoom=" + debug_numRoom + ", numTouch=" + debug_numTouch);
		}
		if (!flag)
		{
			Log.Error("Found no good player start spot. Choosing randomly.");
			Log.Message(" i=" + num + ", numStand=" + debug_numStand + ", numRoom=" + debug_numRoom + ", numTouch=" + debug_numTouch);
			loc = GenCellFinder.RandomCellWith(validator);
		}
		MapGenerator.PlayerStartSpot = loc;
	}
}
