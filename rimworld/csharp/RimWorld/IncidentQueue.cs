using System.Collections;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace RimWorld;

public class IncidentQueue : Saveable
{
	private List<QueuedIncident> queuedIncidents = new List<QueuedIncident>();

	public int Count => queuedIncidents.Count;

	public string DebugQueueReadout
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (QueuedIncident queuedIncident in queuedIncidents)
			{
				stringBuilder.AppendLine(queuedIncident.ToString() + " (in " + (queuedIncident.occurTick - Find.TickManager.tickCount) + " ticks)");
			}
			return stringBuilder.ToString();
		}
	}

	public IEnumerator GetEnumerator()
	{
		foreach (QueuedIncident queuedIncident in queuedIncidents)
		{
			yield return queuedIncident;
		}
	}

	public void Clear()
	{
		queuedIncidents.Clear();
	}

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref queuedIncidents, "queuedIncidents", LookMode.Deep);
	}

	public void AddQueuedIncident(QueuedIncident qi)
	{
		if (Find.StoryWatcher.storyState.AllowNewQueuedIncident(qi))
		{
			Find.StoryWatcher.storyState.RecordNewQueuedIncident(qi);
			queuedIncidents.Add(qi);
			queuedIncidents.Sort((QueuedIncident a, QueuedIncident b) => a.occurTick.CompareTo(b.occurTick));
		}
	}

	public void IncidentManagerTick()
	{
		for (int i = 0; i < queuedIncidents.Count; i++)
		{
			QueuedIncident queuedIncident = queuedIncidents[i];
			if (queuedIncident.occurTick == Find.TickManager.tickCount)
			{
				if (queuedIncident.def.Worker.StorytellerCanUseNow())
				{
					queuedIncident.def.Worker.TryExecute(queuedIncident.parms);
				}
				queuedIncidents.Remove(queuedIncident);
				i--;
			}
		}
	}
}
