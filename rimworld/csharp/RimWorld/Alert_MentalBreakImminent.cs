using System.Text;
using Verse;

namespace RimWorld;

public class Alert_MentalBreakImminent : Alert
{
	public override string FullExplanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Pawn freeColonist in Find.ListerPawns.FreeColonists)
			{
				if (freeColonist.psychology.MentalBreakImminent)
				{
					stringBuilder.AppendLine("    " + freeColonist.Nickname);
				}
			}
			return string.Format("MentalBreakImminentDesc".Translate(), stringBuilder.ToString());
		}
	}

	public override AlertReport Report
	{
		get
		{
			foreach (Pawn freeColonist in Find.ListerPawns.FreeColonists)
			{
				if (freeColonist.psychology.MentalBreakImminent)
				{
					return AlertReport.CulpritIs(freeColonist);
				}
			}
			return AlertReport.Inactive;
		}
	}

	public Alert_MentalBreakImminent()
	{
		priority = AlertPriority.Critical;
		baseLabel = "MentalBreakImminent".Translate();
	}
}
