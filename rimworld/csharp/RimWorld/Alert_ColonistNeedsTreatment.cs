using System.Collections.Generic;
using System.Linq;
using System.Text;
using Verse;

namespace RimWorld;

public class Alert_ColonistNeedsTreatment : Alert
{
	private IEnumerable<Pawn> NeedingColonists
	{
		get
		{
			foreach (Pawn p in Find.ListerPawns.FreeColonists)
			{
				if (p.healthTracker.CanApplyMedicine && !p.IsInBed())
				{
					yield return p;
				}
			}
		}
	}

	public override string FullExplanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Pawn needingColonist in NeedingColonists)
			{
				stringBuilder.AppendLine("    " + needingColonist.Nickname);
			}
			return string.Format("ColonistNeedsTreatmentDesc".Translate(), stringBuilder.ToString());
		}
	}

	public override AlertReport Report
	{
		get
		{
			Pawn pawn = NeedingColonists.FirstOrDefault();
			if (pawn == null)
			{
				return false;
			}
			return AlertReport.CulpritIs(pawn);
		}
	}

	public Alert_ColonistNeedsTreatment()
	{
		priority = AlertPriority.High;
		baseLabel = "ColonistNeedsTreatment".Translate();
	}
}
