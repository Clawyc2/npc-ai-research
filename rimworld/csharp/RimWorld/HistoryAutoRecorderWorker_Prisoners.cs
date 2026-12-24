using Verse;

namespace RimWorld;

public class HistoryAutoRecorderWorker_Prisoners : HistoryAutoRecorderWorker
{
	public override float PullRecord()
	{
		return Find.ListerPawns.PrisonersOfColonyCount;
	}
}
