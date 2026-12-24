using Verse;

namespace RimWorld;

public class Alert_PasteDispenserNeedsHopper : Alert
{
	public override AlertReport Report
	{
		get
		{
			foreach (Building_NutrientPasteDispenser item in Find.ListerBuildings.AllBuildingsColonistOfClass<Building_NutrientPasteDispenser>())
			{
				bool flag = false;
				ThingDef thingDef = ThingDef.Named("Hopper");
				foreach (IntVec3 item2 in GenAdj.AdjacentSquaresCardinal(item))
				{
					Thing building = item2.GetBuilding();
					if (building != null && building.def == thingDef)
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

	public Alert_PasteDispenserNeedsHopper()
	{
		priority = AlertPriority.High;
		baseLabel = "NeedFoodHopper".Translate();
		baseExplanation = "NeedFoodHopperDesc".Translate();
	}
}
