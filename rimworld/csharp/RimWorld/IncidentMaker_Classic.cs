using System.Collections.Generic;
using System.Linq;
using System.Text;
using Verse;

namespace RimWorld;

public class IncidentMaker_Classic : IncidentMaker
{
	public IncidentMaker_Classic(Storyteller teller)
		: base(teller)
	{
	}

	protected override IEnumerable<QueuedIncident> NewIncidentSet()
	{
		if (GenDate.DaysPassed <= 2)
		{
			yield break;
		}
		if (base.IntervalsPassed == 14)
		{
			QueuedIncident qi2 = new QueuedIncident(IncidentDef.Named("VisitorGroup"));
			qi2.parms = new IncidentParms();
			qi2.parms.threatPoints = Rand.Range(40, 100);
			yield return qi2;
		}
		if (base.IntervalsPassed == 18)
		{
			QueuedIncident qi = new QueuedIncident(IncidentDefUtility.RandomSmallThreat())
			{
				parms = new IncidentParms()
			};
			if (qi.def.pointsScaleable)
			{
				qi.parms.threatPoints = Rand.Range(40, 100);
			}
			yield return qi;
		}
		if (Rand.Value < base.Def.classic_RandomEventChance)
		{
			IncidentDef selectedDef = NoThreatIncidents().RandomElementByWeight((IncidentDef incDef) => AdjustedNonThreatIncidentChance(incDef));
			yield return new QueuedIncident(selectedDef);
		}
		int threatDays = base.DaysPassed - 2;
		float threatCyclePos = (float)(threatDays % base.Def.threatCycleLength) / (float)base.Def.threatCycleLength;
		if (threatDays <= 0 || !(threatCyclePos > 0.5f))
		{
			yield break;
		}
		int ticksSinceBigThreat = Find.TickManager.tickCount - base.StoryState.LastBigThreatQueueTick;
		if (ticksSinceBigThreat > base.Def.minIntervalBigThreats && (((double)ticksSinceBigThreat > (double)base.Def.threatCycleLength * 0.8 && threatCyclePos > 0.85f) || Rand.Value < base.Def.classic_BigThreatChance))
		{
			QueuedIncident bt = QueuedBigThreat();
			if (bt != null)
			{
				yield return bt;
			}
		}
		if (base.DaysPassed > 8 && Rand.Value < base.Def.classic_SmallThreatChance)
		{
			QueuedIncident st = QueuedSmallThreat();
			if (st != null)
			{
				yield return st;
			}
		}
	}

	private IEnumerable<IncidentDef> NoThreatIncidents()
	{
		return IncidentDefUtility.CurrentlyUsableIncidents.Where((IncidentDef inc) => inc.threatLevel == IncidentThreatLevel.NoThreat);
	}

	private float AdjustedNonThreatIncidentChance(IncidentDef incDef)
	{
		float num = incDef.chance;
		if (incDef.populationEffect >= IncidentPopulationEffect.Increase)
		{
			num *= Find.Storyteller.intenderPopulation.PopulationIntent;
		}
		if (incDef.populationEffect <= IncidentPopulationEffect.Decrease)
		{
			num *= 0f - Find.Storyteller.intenderPopulation.PopulationIntent;
		}
		if (num < 0f)
		{
			num = 0f;
		}
		return num;
	}

	public override IncidentParms ParmsNow()
	{
		return IncidentMakerUtility.DefaultParmsNow(base.Def);
	}

	private QueuedIncident QueuedBigThreat()
	{
		IncidentDef def2 = ((Find.StoryWatcher.statsRecord.numRaidsEnemy > 4) ? DefDatabase<IncidentDef>.AllDefs.Where((IncidentDef def) => def.threatLevel == IncidentThreatLevel.BigThreat).RandomElementByWeight((IncidentDef def) => def.chance) : DefDatabase<IncidentDef>.GetNamed("RaidEnemy"));
		QueuedIncident queuedIncident = new QueuedIncident(def2);
		queuedIncident.parms = ParmsNow();
		return queuedIncident;
	}

	private QueuedIncident QueuedSmallThreat()
	{
		QueuedIncident queuedIncident = new QueuedIncident(IncidentDefUtility.RandomSmallThreat());
		queuedIncident.parms = ParmsNow();
		return queuedIncident;
	}

	public override void DebugLogIncidentChances(IncidentThreatLevel threatLevel)
	{
		if (threatLevel != 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("PopulationIntent: " + teller.intenderPopulation.PopulationIntent + ", AdjustedPopulation: " + teller.intenderPopulation.AdjustedPopulation);
		foreach (IncidentDef item in NoThreatIncidents())
		{
			stringBuilder.AppendLine(item.defName.PadRight(25) + AdjustedNonThreatIncidentChance(item));
		}
		Log.Message(stringBuilder.ToString());
	}
}
