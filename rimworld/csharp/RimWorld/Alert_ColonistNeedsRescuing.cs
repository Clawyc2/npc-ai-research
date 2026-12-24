using System.Collections.Generic;
using System.Linq;
using System.Text;
using Verse;

namespace RimWorld;

public class Alert_ColonistNeedsRescuing : Alert
{
	private IEnumerable<Pawn> ColonistsNeedingRescue
	{
		get
		{
			foreach (Pawn p in Find.ListerPawns.FreeColonists)
			{
				if (p.Incapacitated && !p.IsInBed() && p.holder == null)
				{
					yield return p;
				}
			}
		}
	}

	public override string FullLabel
	{
		get
		{
			if (ColonistsNeedingRescue.Count() == 1)
			{
				return "ColonistNeedsRescue".Translate();
			}
			return "ColonistsNeedRescue".Translate();
		}
	}

	public override string FullExplanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Pawn item in ColonistsNeedingRescue)
			{
				stringBuilder.AppendLine("    " + item.Nickname);
			}
			return string.Format("ColonistsNeedRescueDesc".Translate(), stringBuilder.ToString());
		}
	}

	public override AlertReport Report => AlertReport.CulpritIs(ColonistsNeedingRescue.FirstOrDefault());

	public Alert_ColonistNeedsRescuing()
	{
		priority = AlertPriority.Critical;
	}
}
