using System.Collections.Generic;
using System.Linq;
using System.Text;
using Verse;

namespace RimWorld;

public class Alert_Starvation : Alert
{
	private IEnumerable<Pawn> StarvingColonists => Find.ListerPawns.FreeColonists.Where((Pawn p) => p.food.Food.Starving);

	public override string FullExplanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Pawn starvingColonist in StarvingColonists)
			{
				stringBuilder.AppendLine("    " + starvingColonist.Nickname);
			}
			return string.Format("StarvationDesc".Translate(), stringBuilder.ToString());
		}
	}

	public override AlertReport Report => AlertReport.CulpritIs(StarvingColonists.FirstOrDefault());

	public Alert_Starvation()
	{
		priority = AlertPriority.High;
		baseLabel = "Starvation".Translate();
	}
}
