using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class PowerNetMaker
{
	private static HashSet<Building> closedSet = new HashSet<Building>();

	private static HashSet<Building> openSet = new HashSet<Building>();

	private static HashSet<Building> currentSet = new HashSet<Building>();

	private static IEnumerable<CompPower> ContiguousPowerBuildings(Building root)
	{
		closedSet.Clear();
		currentSet.Clear();
		openSet.Add(root);
		do
		{
			foreach (Building item in openSet)
			{
				closedSet.Add(item);
			}
			HashSet<Building> hashSet = currentSet;
			currentSet = openSet;
			openSet = hashSet;
			openSet.Clear();
			foreach (Building item2 in currentSet)
			{
				foreach (IntVec3 item3 in GenAdj.AdjacentSquaresCardinal(item2))
				{
					foreach (Thing item4 in Find.ThingGrid.ThingsAt(item3))
					{
						if (item4 is Building building && building.TransmitsPower && !openSet.Contains(building) && !currentSet.Contains(building) && !closedSet.Contains(building))
						{
							openSet.Add(building);
							break;
						}
					}
				}
			}
		}
		while (openSet.Count > 0);
		return closedSet.Select((Building b) => b.PowerComp);
	}

	public static PowerNet NewPowerNetStartingFrom(Building root)
	{
		return new PowerNet(ContiguousPowerBuildings(root));
	}

	public static void UpdateVisualLinkagesFor(PowerNet net)
	{
	}
}
