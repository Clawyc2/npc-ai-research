using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class Alert_TableNeedsChairs : Alert
{
	public override AlertReport Report
	{
		get
		{
			IEnumerable<Building> enumerable = Find.ListerBuildings.AllBuildingsColonistOfType(EntityType.Building_Table);
			foreach (Building item in enumerable)
			{
				bool flag = false;
				foreach (IntVec3 item2 in GenAdj.AdjacentSquaresCardinal(item))
				{
					if (Find.ThingGrid.CellContains(item2, EntityType.Building_Chair))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return AlertReport.CulpritIs(item);
				}
			}
			return AlertReport.Inactive;
		}
	}

	public Alert_TableNeedsChairs()
	{
		priority = AlertPriority.Medium;
		baseLabel = "TableNeedsChairs".Translate();
		baseExplanation = "TableNeedsChairsDesc".Translate();
	}
}
