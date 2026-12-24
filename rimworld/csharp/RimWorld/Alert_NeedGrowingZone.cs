using System.Linq;
using Verse;

namespace RimWorld;

public class Alert_NeedGrowingZone : Alert
{
	public override AlertReport Report
	{
		get
		{
			if (GenDate.DaysPassed > 8)
			{
				return false;
			}
			return !Find.ZoneManager.ZonesOfType<Zone_Growing>().Any();
		}
	}

	public Alert_NeedGrowingZone()
	{
		priority = AlertPriority.High;
		baseLabel = "NeedGrowingZone".Translate();
		baseExplanation = "NeedGrowingZoneDesc".Translate();
	}
}
