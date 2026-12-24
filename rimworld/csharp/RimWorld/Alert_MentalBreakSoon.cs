using System.Collections.Generic;
using System.Linq;
using System.Text;
using Verse;

namespace RimWorld;

public class Alert_MentalBreakSoon : Alert
{
	private IEnumerable<Pawn> NearBreakColonists
	{
		get
		{
			foreach (Pawn p in Find.ListerPawns.FreeColonists)
			{
				if (!p.Incapacitated && p.psychology.MentalBreakApproaching)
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
			foreach (Pawn nearBreakColonist in NearBreakColonists)
			{
				stringBuilder.AppendLine("    " + nearBreakColonist.Nickname);
			}
			return string.Format("MentalBreakSoonDesc".Translate(), stringBuilder.ToString());
		}
	}

	public override AlertReport Report
	{
		get
		{
			Pawn pawn = NearBreakColonists.FirstOrDefault();
			if (pawn != null)
			{
				return AlertReport.CulpritIs(pawn);
			}
			return AlertReport.Inactive;
		}
	}

	public Alert_MentalBreakSoon()
	{
		priority = AlertPriority.Critical;
		baseLabel = "MentalBreakSoon".Translate();
	}
}
