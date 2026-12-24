using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public class IncidentMaker_Random : IncidentMaker
{
	public IncidentMaker_Random(Storyteller teller)
		: base(teller)
	{
	}

	protected override IEnumerable<QueuedIncident> NewIncidentSet()
	{
		if (GenDate.DaysPassed < 3)
		{
			yield break;
		}
		float averageIncidentsPerInterval = teller.def.random_AverageIncidentsPerDay / 4f;
		int numIncidents = 0;
		float selector = Rand.Value;
		if (selector < averageIncidentsPerInterval * 0.15f)
		{
			numIncidents = 2;
		}
		else if (selector < averageIncidentsPerInterval * 0.85f)
		{
			numIncidents = 1;
		}
		for (int i = 0; i < numIncidents; i++)
		{
			IncidentThreatLevel threatLevel = DecideThreatLevel();
			IncidentParms parms = ParmsNow();
			IncidentDef incDef = (from idef in IncidentDefUtility.CurrentlyUsableIncidents
				where idef.threatLevel == threatLevel
				where idef.threatLevel == IncidentThreatLevel.NoThreat || idef.minThreatPoints <= parms.threatPoints
				select idef).RandomElementByWeight((IncidentDef e) => e.chance);
			yield return new QueuedIncident(incDef)
			{
				parms = parms
			};
		}
	}

	private IncidentThreatLevel DecideThreatLevel()
	{
		int num = Find.TickManager.tickCount - Find.StoryWatcher.storyState.LastBigThreatQueueTick;
		if (num > 20000 * base.Def.random_MaxBigThreatIntervalDays)
		{
			return IncidentThreatLevel.BigThreat;
		}
		float max = base.Def.random_NoThreatWeight + base.Def.random_SmallThreatWeight + base.Def.random_LargeThreatWeight;
		float num2 = Rand.Range(0f, max);
		if (num2 < base.Def.random_NoThreatWeight)
		{
			return IncidentThreatLevel.NoThreat;
		}
		if (num2 < base.Def.random_NoThreatWeight + base.Def.random_SmallThreatWeight)
		{
			return IncidentThreatLevel.SmallThreat;
		}
		return IncidentThreatLevel.BigThreat;
	}

	public override IncidentParms ParmsNow()
	{
		IncidentParms incidentParms = IncidentMakerUtility.DefaultParmsNow(teller.def);
		incidentParms.threatPoints *= Rand.Range(0.6f, 1.5f);
		return incidentParms;
	}
}
