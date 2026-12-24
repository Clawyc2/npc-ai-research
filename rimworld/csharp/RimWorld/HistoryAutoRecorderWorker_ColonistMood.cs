using System.Linq;
using Verse;

namespace RimWorld;

public class HistoryAutoRecorderWorker_ColonistMood : HistoryAutoRecorderWorker
{
	public override float PullRecord()
	{
		if (Find.ListerPawns.FreeColonistsCount == 0)
		{
			return 0f;
		}
		return Find.ListerPawns.FreeColonists.Average((Pawn x) => x.psychology.mood.PercentFull) * 100f;
	}
}
