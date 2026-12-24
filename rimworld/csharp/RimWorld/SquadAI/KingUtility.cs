using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld.SquadAI;

public static class KingUtility
{
	public static Brain GetSquadBrain(this Pawn p)
	{
		return Find.SquadBrianManager.SquadBrainFor(p);
	}

	public static IntVec3 GoodRaiderDropSpot_Outside()
	{
		int num = 0;
		float num2 = 65f;
		IntVec3 intVec;
		while (true)
		{
			intVec = GenCellFinder.RandomCell();
			num++;
			if (!DroppableOutside(intVec))
			{
				continue;
			}
			if (num > 300)
			{
				return intVec;
			}
			num2 -= 0.2f;
			IEnumerable<Thing> enumerable = Find.ListerPawns.FreeColonists.Cast<Thing>().Concat(Find.ListerBuildings.allBuildingsColonist.Cast<Thing>());
			bool flag = false;
			foreach (Thing item in enumerable)
			{
				if ((intVec - item.Position).LengthHorizontalSquared < num2 * num2)
				{
					flag = true;
					break;
				}
			}
			if (!flag && intVec.CanReachColony())
			{
				break;
			}
		}
		return intVec;
	}

	private static bool DroppableOutside(IntVec3 sq)
	{
		return sq.Standable() && !Find.RoofGrid.Roofed(sq);
	}

	private static bool DroppableInside(IntVec3 spot)
	{
		return spot.Standable() && (!Find.RoofGrid.Roofed(spot) || !Find.RoofGrid.RoofDefAt(spot).isThickRoof);
	}

	public static bool TryFindGoodRaiderDropSpot_Inside(out IntVec3 spot)
	{
		int num = 0;
		do
		{
			Pawn pawn = Find.ListerPawns.FreeColonists.RandomElement();
			spot = GenCellFinder.RandomStandableClosewalkCellNear(pawn.Position, 10);
			if (DroppableInside(spot))
			{
				return true;
			}
			num++;
		}
		while (num <= 300);
		spot = GenCellFinder.RandomCellWith((IntVec3 c) => DroppableInside(c));
		return false;
	}
}
