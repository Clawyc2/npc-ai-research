using System.Collections.Generic;
using System.Linq;
using System.Text;
using Verse;

namespace RimWorld;

public class Alert_ColonistsIdle : Alert
{
	private IEnumerable<Pawn> IdleColonists => Find.ListerPawns.FreeColonists.Where((Pawn p) => p.MindState.IsIdle);

	public override string FullLabel => string.Format("ColonistsIdle".Translate(), GenString.NumberString(IdleColonists.Count()));

	public override string FullExplanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Pawn idleColonist in IdleColonists)
			{
				stringBuilder.AppendLine("    " + idleColonist.Nickname);
			}
			return string.Format("ColonistsIdleDesc".Translate(), stringBuilder.ToString());
		}
	}

	public override AlertReport Report
	{
		get
		{
			if (GenDate.DaysPassed < 1)
			{
				return AlertReport.Inactive;
			}
			return IdleColonists.FirstOrDefault();
		}
	}

	public Alert_ColonistsIdle()
	{
		priority = AlertPriority.Medium;
	}
}
