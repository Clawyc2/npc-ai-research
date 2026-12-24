using Verse;

namespace RimWorld;

public class Alert_LowFood : Alert
{
	public override string FullExplanation => string.Format("LowFoodDesc".Translate(), Find.ResourceCounter.TotalNutrition);

	public override AlertReport Report
	{
		get
		{
			if (Find.TickManager.tickCount < 100000)
			{
				return false;
			}
			return Find.ResourceCounter.TotalNutrition < 100f;
		}
	}

	public Alert_LowFood()
	{
		priority = AlertPriority.High;
		baseLabel = "LowFood".Translate();
	}
}
