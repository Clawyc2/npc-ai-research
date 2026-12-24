using System.Collections.Generic;
using Verse;

namespace RimWorld;

public static class ShipUtility
{
	private static List<Building> closedSet = new List<Building>();

	private static List<Building> openSet = new List<Building>();

	public static IEnumerable<Building> ShipBuildingsAttachedTo(Building root)
	{
		closedSet.Clear();
		openSet.Clear();
		openSet.Add(root);
		while (openSet.Count > 0)
		{
			Building building = openSet[openSet.Count - 1];
			openSet.Remove(building);
			closedSet.Add(building);
			foreach (IntVec3 item in GenAdj.AdjacentSquaresCardinal(building))
			{
				Building building2 = item.GetBuilding();
				if (building2 != null && building2.def.building.shipPart && !closedSet.Contains(building2) && !openSet.Contains(building2))
				{
					openSet.Add(building2);
				}
			}
		}
		return closedSet;
	}
}
