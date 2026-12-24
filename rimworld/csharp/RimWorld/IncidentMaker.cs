using System.Collections.Generic;
using System.Text;
using Verse;

namespace RimWorld;

public abstract class IncidentMaker : Saveable
{
	public const int QueueInterval = 5000;

	protected const int IntervalsPerDay = 4;

	public Storyteller teller;

	protected StorytellerDef Def => teller.def;

	protected IncidentQueue IncQueue => Find.Storyteller.incidentQueue;

	protected StoryState StoryState => Find.StoryWatcher.storyState;

	protected int IntervalsPassed => Find.TickManager.tickCount / 5000;

	protected int DaysPassed => IntervalsPassed / 4;

	public IncidentMaker(Storyteller teller)
	{
		this.teller = teller;
	}

	public void IncidentMakerTick()
	{
		if (Find.TickManager.tickCount % 5000 != 5)
		{
			return;
		}
		if (IncQueue.Count > 0)
		{
			Log.Error("Incidents left over after a queue interval:\n");
			foreach (object item in IncQueue)
			{
				Log.Message("    " + item);
			}
			IncQueue.Clear();
		}
		foreach (QueuedIncident item2 in NewIncidentSet())
		{
			if (item2.def.minThreatPoints >= 0f && item2.parms.threatPoints < item2.def.minThreatPoints)
			{
				Log.Warning(string.Concat("Queued ", item2.def, " with ", item2.parms.threatPoints, " threat points when the minimum is ", item2.def.minThreatPoints));
			}
			IncQueue.AddQueuedIncident(item2);
		}
	}

	protected abstract IEnumerable<QueuedIncident> NewIncidentSet();

	public virtual void DebugLogIncidentChances(IncidentThreatLevel threat)
	{
	}

	public void DebugLogTestFutureIncidents()
	{
		StoryState storyState = Find.StoryWatcher.storyState;
		int tickCount = Find.TickManager.tickCount;
		Find.StoryWatcher.storyState = new StoryState();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Test story events:");
		for (int i = 0; i < 240; i++)
		{
			foreach (QueuedIncident item in NewIncidentSet())
			{
				if (!Find.StoryWatcher.storyState.AllowNewQueuedIncident(item))
				{
					stringBuilder.AppendLine("    DISALLOWED " + item);
					continue;
				}
				Find.StoryWatcher.storyState.RecordNewQueuedIncident(item);
				stringBuilder.AppendLine("    " + item);
			}
			Find.TickManager.tickCount += 5000;
		}
		Log.Message(stringBuilder.ToString());
		Find.TickManager.tickCount = tickCount;
		Find.StoryWatcher.storyState = storyState;
	}

	public virtual void ExposeData()
	{
	}

	public abstract IncidentParms ParmsNow();
}
