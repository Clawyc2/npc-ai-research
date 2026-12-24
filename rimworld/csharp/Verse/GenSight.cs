using System;

namespace Verse;

public static class GenSight
{
	public static bool LineOfSight(IntVec3 start, IntVec3 end, bool skipFirstSquare = false)
	{
		if (!start.InBounds() || !end.InBounds())
		{
			return false;
		}
		int num = Math.Abs(end.x - start.x);
		int num2 = Math.Abs(end.z - start.z);
		int num3 = start.x;
		int num4 = start.z;
		int num5 = 1 + num + num2;
		int num6 = ((end.x > start.x) ? 1 : (-1));
		int num7 = ((end.z > start.z) ? 1 : (-1));
		int num8 = num - num2;
		num *= 2;
		num2 *= 2;
		IntVec3 intVec = default(IntVec3);
		while (num5 > 1)
		{
			intVec.x = num3;
			intVec.z = num4;
			if ((!skipFirstSquare || !(intVec == start)) && !intVec.CanBeSeenOverFast())
			{
				return false;
			}
			if (num8 > 0)
			{
				num3 += num6;
				num8 -= num2;
			}
			else
			{
				num4 += num7;
				num8 += num;
			}
			num5--;
		}
		return true;
	}
}
