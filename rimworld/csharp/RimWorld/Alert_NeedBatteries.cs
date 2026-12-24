using Verse;

namespace RimWorld;

public class Alert_NeedBatteries : Alert
{
	public override AlertReport Report
	{
		get
		{
			if (Find.ListerBuildings.ColonistsHaveBuilding(EntityType.Building_Battery))
			{
				return false;
			}
			if (!Find.ListerBuildings.ColonistsHaveBuilding(ThingDef.Named("SolarGenerator")))
			{
				return false;
			}
			if (Find.ListerBuildings.ColonistsHaveBuilding(ThingDef.Named("GeothermalGenerator")))
			{
				return false;
			}
			return true;
		}
	}

	public Alert_NeedBatteries()
	{
		priority = AlertPriority.Medium;
		baseLabel = "NeedBatteries".Translate();
		baseExplanation = "NeedBatteriesDesc".Translate();
	}
}
