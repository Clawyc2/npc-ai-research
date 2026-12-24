using System.Collections.Generic;
using Verse;

namespace RimWorld;

public static class TradeUtility
{
	public static IEnumerable<Thing> AllLaunchableThings
	{
		get
		{
			HashSet<Thing> countedThings = new HashSet<Thing>();
			foreach (Building_OrbitalTradeBeacon beacon in Find.ListerBuildings.AllBuildingsColonistOfClass<Building_OrbitalTradeBeacon>())
			{
				foreach (IntVec3 sq in beacon.TradeableCells)
				{
					if (Find.RoofGrid.Roofed(sq))
					{
						continue;
					}
					foreach (Thing t in Find.ThingGrid.ThingsAt(sq))
					{
						if (!countedThings.Contains(t))
						{
							countedThings.Add(t);
							yield return t;
						}
					}
				}
			}
		}
	}
}
