using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public class IncidentMaker_Friendly : IncidentMaker
{
	public IncidentMaker_Friendly(Storyteller teller)
		: base(teller)
	{
	}

	protected override IEnumerable<QueuedIncident> NewIncidentSet()
	{
		if (Find.TickManager.tickCount < 20000)
		{
			yield break;
		}
		if (Rand.Value < 0.25f)
		{
			List<IncidentDef> randIncidents = IncidentDefUtility.CurrentlyUsableIncidents.ToList();
			randIncidents.RemoveAll((IncidentDef inc) => inc.populationEffect > IncidentPopulationEffect.None && Rand.Value > Find.Storyteller.intenderPopulation.PopulationIntent);
			randIncidents.RemoveAll((IncidentDef inc) => inc.threatLevel > IncidentThreatLevel.NoThreat);
			if (GenDate.DaysPassed < 14 || Rand.Value < base.Def.friendly_UnfavorableEventSkipChance)
			{
				randIncidents.RemoveAll((IncidentDef inc) => inc.favorability < Favorability.Neutral);
			}
			IncidentDef incident = randIncidents.RandomElementByWeight((IncidentDef def) => def.chance);
			yield return new QueuedIncident(incident)
			{
				parms = ParmsNow()
			};
		}
		if (GenDate.DaysPassed <= 14)
		{
			yield break;
		}
		int ticksSinceBigThreat = Find.TickManager.tickCount - base.StoryState.LastBigThreatQueueTick;
		if (ticksSinceBigThreat > base.Def.friendly_MinTicksBetweenBigThreats && Rand.Value < base.Def.friendly_BigThreatChance)
		{
			IncidentParms threatParms = ParmsNow();
			IncidentDef iDef = DefDatabase<IncidentDef>.AllDefs.Where((IncidentDef def) => def.threatLevel >= IncidentThreatLevel.BigThreat && def.minThreatPoints < threatParms.threatPoints).RandomElementByWeight((IncidentDef def) => def.chance);
			yield return new QueuedIncident(iDef)
			{
				parms = threatParms
			};
		}
	}

	public override IncidentParms ParmsNow()
	{
		IncidentParms incidentParms = IncidentMakerUtility.DefaultParmsNow(teller.def);
		if (incidentParms.threatPoints > 120f)
		{
			incidentParms.threatPoints = 120f;
		}
		return incidentParms;
	}
}
