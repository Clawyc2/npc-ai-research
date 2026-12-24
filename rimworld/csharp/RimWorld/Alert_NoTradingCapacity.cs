using Verse;

namespace RimWorld;

public class Alert_NoTradingCapacity : Alert
{
	public override AlertReport Report
	{
		get
		{
			if (GenDate.DaysPassed < 5)
			{
				return AlertReport.Inactive;
			}
			if (Find.ListerBuildings.ColonistsHaveBuilding(ThingDefOf.CommsConsole))
			{
				return AlertReport.Inactive;
			}
			return AlertReport.Active;
		}
	}

	public Alert_NoTradingCapacity()
	{
		priority = AlertPriority.Medium;
		baseLabel = "NoTradingCapacity".Translate();
		baseExplanation = "NoTradingCapacityDesc".Translate();
	}
}
