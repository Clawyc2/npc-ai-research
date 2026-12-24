using System.Linq;
using Verse;

namespace RimWorld;

public class Alert_BuildARoom : Alert
{
	public override AlertReport Report
	{
		get
		{
			if (GenDate.DaysPassed > 2)
			{
				return false;
			}
			if (Find.ListerBuildings.AllBuildingsColonistOfType(EntityType.Wall).Count() < 4)
			{
				return AlertReport.Active;
			}
			if (!Find.ListerBuildings.ColonistsHaveBuilding(EntityType.Door))
			{
				return AlertReport.Active;
			}
			return AlertReport.Inactive;
		}
	}

	public Alert_BuildARoom()
	{
		priority = AlertPriority.High;
		baseLabel = "BuildARoom".Translate();
		baseExplanation = "BuildARoomDesc".Translate();
	}
}
