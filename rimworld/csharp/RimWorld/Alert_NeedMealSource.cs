using System.Linq;
using Verse;

namespace RimWorld;

public class Alert_NeedMealSource : Alert
{
	public override AlertReport Report
	{
		get
		{
			if (GenDate.DaysPassed < 2)
			{
				return false;
			}
			if (Find.ListerBuildings.allBuildingsColonist.Any((Building b) => b.def == ThingDefOf.NutrientPasteDispenser || b.def == ThingDefOf.CookStove))
			{
				return false;
			}
			return true;
		}
	}

	public Alert_NeedMealSource()
	{
		priority = AlertPriority.Medium;
		baseLabel = "NeedMealSource".Translate();
		baseExplanation = "NeedMealSourceDesc".Translate();
	}
}
