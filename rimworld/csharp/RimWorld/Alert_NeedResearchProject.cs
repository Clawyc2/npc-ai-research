using Verse;

namespace RimWorld;

public class Alert_NeedResearchProject : Alert
{
	public override AlertReport Report => Find.ResearchManager.currentProj == null && Find.ListerBuildings.ColonistsHaveBuilding(ThingDef.Named("ResearchBench")) && Find.ResearchManager.ProjectsAreAvailable;

	public Alert_NeedResearchProject()
	{
		priority = AlertPriority.Medium;
		baseLabel = "NeedResearchProject".Translate();
		baseExplanation = "NeedResearchProjectDesc".Translate();
	}
}
