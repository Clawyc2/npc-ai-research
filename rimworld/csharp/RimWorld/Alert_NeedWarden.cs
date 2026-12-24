using System.Linq;
using Verse;

namespace RimWorld;

public class Alert_NeedWarden : Alert
{
	public override AlertReport Report
	{
		get
		{
			if (!Find.ListerPawns.PrisonersOfColony.Any())
			{
				return AlertReport.Inactive;
			}
			foreach (Pawn freeColonist in Find.ListerPawns.FreeColonists)
			{
				if (!freeColonist.Incapacitated && freeColonist.playerController != null && freeColonist.workSettings.ActiveWorkTypesByPriority.Contains(WorkTypeDefOf.Warden))
				{
					return AlertReport.Inactive;
				}
			}
			return AlertReport.CulpritIs(Find.ListerPawns.PrisonersOfColony.First());
		}
	}

	public Alert_NeedWarden()
	{
		priority = AlertPriority.High;
		baseLabel = "NeedWarden".Translate();
		baseExplanation = "NeedWardenDesc".Translate();
	}
}
