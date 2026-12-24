using Verse;

namespace RimWorld;

public class Alert_NeedDefenses : Alert
{
	public override AlertReport Report
	{
		get
		{
			if (GenDate.DaysPassed < 3)
			{
				return false;
			}
			if (GenDate.DaysPassed >= 13)
			{
				return false;
			}
			if (Find.ListerBuildings.ColonistsHaveBuilding(EntityType.Building_Turret))
			{
				return false;
			}
			return true;
		}
	}

	public Alert_NeedDefenses()
	{
		priority = AlertPriority.High;
		baseLabel = "NeedDefenses".Translate();
		baseExplanation = "NeedDefensesDesc".Translate();
	}
}
