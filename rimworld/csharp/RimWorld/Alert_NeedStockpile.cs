using System.Linq;
using Verse;

namespace RimWorld;

public class Alert_NeedStockpile : Alert
{
	public override AlertReport Report
	{
		get
		{
			if (GenDate.DaysPassed > 5)
			{
				return false;
			}
			if (Find.SlotGroupManager.AllGroups.Any())
			{
				return false;
			}
			return true;
		}
	}

	public Alert_NeedStockpile()
	{
		priority = AlertPriority.High;
		baseLabel = "AlertNeedStockpile".Translate();
		baseExplanation = "AlertNeedStockpileDesc".Translate();
	}
}
