using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class StoryState : Saveable
{
	private int lastBigThreatQueueTick = -1;

	private Dictionary<IncidentDef, int> lastQueueTicks = new Dictionary<IncidentDef, int>();

	public int LastBigThreatQueueTick
	{
		get
		{
			if (lastBigThreatQueueTick > Find.TickManager.tickCount + 5000)
			{
				Log.Error("Latest big threat queue time was " + lastBigThreatQueueTick + " at tick " + Find.TickManager.tickCount + ". This is too far in the future. Resetting.");
				lastBigThreatQueueTick = Find.TickManager.tickCount - 1;
			}
			return lastBigThreatQueueTick;
		}
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref lastBigThreatQueueTick, "lastBigThreatQueueTick", 0, forceSave: true);
		Scribe_Collections.LookDictionary(ref lastQueueTicks, "lastQueueTicks", LookMode.DefReference, LookMode.Value);
	}

	public bool AllowNewQueuedIncident(QueuedIncident qi)
	{
		if (lastQueueTicks.TryGetValue(qi.def, out var value))
		{
			float num = (float)(qi.occurTick - value) / 20000f;
			return num >= (float)qi.def.minRefireDays;
		}
		return true;
	}

	public void RecordNewQueuedIncident(QueuedIncident qi)
	{
		if (qi.def.threatLevel == IncidentThreatLevel.BigThreat)
		{
			if (lastBigThreatQueueTick <= qi.occurTick)
			{
				lastBigThreatQueueTick = qi.occurTick;
			}
			else
			{
				Log.Error(string.Concat("Queueing threats backwards in time (", qi, ")"));
			}
			Find.StoryWatcher.statsRecord.numBigThreats++;
		}
		if (lastQueueTicks.ContainsKey(qi.def))
		{
			lastQueueTicks[qi.def] = qi.occurTick;
		}
		else
		{
			lastQueueTicks.Add(qi.def, qi.occurTick);
		}
	}
}
