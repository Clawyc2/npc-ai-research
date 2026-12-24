using System;
using System.Text;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Storyteller : Saveable
{
	public StorytellerDef def;

	public float challengeScale = -1f;

	public AnimalSpawner animalSpawner = new AnimalSpawner();

	public IncidentQueue incidentQueue = new IncidentQueue();

	public WeatherDecider weatherDecider = new WeatherDecider();

	public IncidentMaker incidentMaker;

	public StoryIntender_Population intenderPopulation;

	public static readonly Vector2 PortraitSizeTiny = new Vector2(116f, 124f);

	public static readonly Vector2 PortraitSizeLarge = new Vector2(580f, 620f);

	public string DebugReadout
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Storyteller : " + def.label);
			stringBuilder.AppendLine(intenderPopulation.DebugReadout);
			stringBuilder.AppendLine("Event queue:");
			stringBuilder.AppendLine(incidentQueue.DebugQueueReadout);
			stringBuilder.AppendLine("Wealth: " + Find.StoryWatcher.watcherWealth.WealthTotal);
			stringBuilder.AppendLine("DaysSinceSeriousDamage: " + Find.StoryWatcher.watcherDamage.DaysSinceSeriousDamage);
			stringBuilder.AppendLine("numRaidsEnemy: " + Find.StoryWatcher.statsRecord.numRaidsEnemy);
			stringBuilder.AppendLine("LastBigThreatQueueTick: " + Find.StoryWatcher.storyState.LastBigThreatQueueTick.TickstoDaysString());
			stringBuilder.AppendLine("TotalThreatFactor: " + Find.StoryWatcher.watcherRampUp.TotalThreatPointsFactor.ToString("F5"));
			stringBuilder.AppendLine("   ShortFactor: " + Find.StoryWatcher.watcherRampUp.ShortTermFactor.ToString("F5"));
			stringBuilder.AppendLine("   LongFactor: " + Find.StoryWatcher.watcherRampUp.LongTermFactor.ToString("F5"));
			stringBuilder.AppendLine("Current default threat params:");
			IncidentParms incidentParms = incidentMaker.ParmsNow();
			stringBuilder.AppendLine("    points: " + incidentParms.threatPoints);
			stringBuilder.AppendLine("    maxSquadCost: " + incidentParms.raidMaxSquadCost);
			return stringBuilder.ToString();
		}
	}

	public Storyteller()
	{
	}

	public Storyteller(StorytellerDef def, float challengeScale)
	{
		this.def = def;
		this.challengeScale = challengeScale;
		incidentMaker = (IncidentMaker)Activator.CreateInstance(def.incidentMakerClass, this);
		intenderPopulation = new StoryIntender_Population(this);
	}

	public void ExposeData()
	{
		Scribe_Defs.LookDef(ref def, "def");
		Scribe_Values.LookValue(ref challengeScale, "challengeScale", 0f);
		Scribe_Deep.LookDeep(ref animalSpawner, "animalSpawner");
		Scribe_Deep.LookDeep(ref incidentQueue, "incidentQueue");
		Scribe_Deep.LookDeep(ref weatherDecider, "weatherDecider");
		Scribe_Deep.LookDeep(ref intenderPopulation, "intenderPopulation", this);
		Scribe_Deep.LookDeep(ref incidentMaker, "incidentMaker", this);
	}

	public virtual void StorytellerTick()
	{
		animalSpawner.AnimalSpawnerTick();
		incidentQueue.IncidentManagerTick();
		weatherDecider.WeatherDeciderTick();
		incidentMaker.IncidentMakerTick();
	}
}
