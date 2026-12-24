using System.Collections.Generic;
using System.Linq;
using System.Text;
using Verse;

namespace RimWorld;

public class Alert_Exhaustion : Alert
{
	private IEnumerable<Pawn> ExhaustedColonists => Find.ListerPawns.FreeColonists.Where((Pawn p) => p.rest.Rest.CurFatigueLevel == FatigueLevel.Exhausted);

	public override string FullExplanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Pawn exhaustedColonist in ExhaustedColonists)
			{
				stringBuilder.AppendLine("    " + exhaustedColonist.Nickname);
			}
			return string.Format("ExhaustionDesc".Translate(), stringBuilder.ToString());
		}
	}

	public override AlertReport Report => AlertReport.CulpritIs(ExhaustedColonists.FirstOrDefault());

	public Alert_Exhaustion()
	{
		priority = AlertPriority.High;
		baseLabel = "Exhaustion".Translate();
	}
}
