using Verse;

namespace RimWorld;

public class Alert_UnforbidStartingResources : Alert
{
	public override AlertReport Report
	{
		get
		{
			if (GenDate.DaysPassed > 5)
			{
				return false;
			}
			return !KnowledgeDatabase.IsLockedComplete(ConceptDefOf.Forbidding);
		}
	}

	public Alert_UnforbidStartingResources()
	{
		priority = AlertPriority.High;
		baseLabel = "AlertUnforbidStartingResources".Translate();
		baseExplanation = "AlertUnforbidStartingResourcesDesc".Translate();
	}
}
