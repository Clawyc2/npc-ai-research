using System.Linq;
using Verse;

namespace RimWorld;

public class Alert_NeedMiner : Alert
{
	public override AlertReport Report
	{
		get
		{
			Designation designation = Find.DesignationManager.allDesignations.Where((Designation d) => d.def == DesignationDefOf.Mine).FirstOrDefault();
			if (designation == null)
			{
				return AlertReport.Inactive;
			}
			foreach (Pawn freeColonist in Find.ListerPawns.FreeColonists)
			{
				if (!freeColonist.Incapacitated && freeColonist.playerController != null && freeColonist.workSettings.ActiveWorkTypesByPriority.Contains(WorkTypeDefOf.Mining))
				{
					return AlertReport.Inactive;
				}
			}
			return AlertReport.CulpritIs(designation.target.Thing);
		}
	}

	public Alert_NeedMiner()
	{
		priority = AlertPriority.High;
		baseLabel = "NeedMiner".Translate();
		baseExplanation = "NeedMinerDesc".Translate();
	}
}
