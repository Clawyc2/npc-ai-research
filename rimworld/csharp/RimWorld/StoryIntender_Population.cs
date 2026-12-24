using System.Text;
using UnityEngine;
using Verse;

namespace RimWorld;

public class StoryIntender_Population : Saveable
{
	public Storyteller teller;

	private int lastPopGainTime = 30000;

	private StorytellerDef Def => teller.def;

	public virtual float PopulationIntent
	{
		get
		{
			float adjustedPopulation = AdjustedPopulation;
			float num = ((adjustedPopulation <= Def.desiredPopulationMin) ? 1f : ((adjustedPopulation >= Def.desiredPopulationCritical) ? (-1f) : ((!(adjustedPopulation <= Def.desiredPopulationMax)) ? (-1f * Mathf.InverseLerp(Def.desiredPopulationMax, Def.desiredPopulationCritical, adjustedPopulation)) : (1f - Mathf.InverseLerp(Def.desiredPopulationMin, Def.desiredPopulationMax, adjustedPopulation)))));
			if (TimeSinceLastGain < Def.desiredPopulationGainInterval && num > 0f)
			{
				float num2 = (float)TimeSinceLastGain / (float)Def.desiredPopulationGainInterval;
				if (num2 < 0.25f)
				{
					num2 = 0.25f;
				}
				num *= num2;
			}
			return num;
		}
	}

	public float AdjustedPopulation
	{
		get
		{
			float num = 0f;
			num += (float)Find.ListerPawns.ColonistCount;
			return num + (float)Find.ListerPawns.PrisonersOfColonyCount * 0.5f;
		}
	}

	public string DebugReadout
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("IntenderPopulation");
			stringBuilder.AppendLine("   adjusted population: " + AdjustedPopulation);
			stringBuilder.AppendLine("   intent : " + PopulationIntent);
			stringBuilder.AppendLine("   last gain time : " + lastPopGainTime);
			stringBuilder.AppendLine("   time since last gain: " + TimeSinceLastGain);
			return stringBuilder.ToString();
		}
	}

	private int TimeSinceLastGain => Find.TickManager.tickCount - lastPopGainTime;

	public StoryIntender_Population()
	{
	}

	public StoryIntender_Population(Storyteller teller)
	{
		this.teller = teller;
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref lastPopGainTime, "lastPopGainTime", 0);
	}

	public void Notify_PopulationGained()
	{
		if (Map.Initialized)
		{
			lastPopGainTime = Find.TickManager.tickCount;
		}
	}

	public void Notify_PopulationGainIncident()
	{
		if (Map.Initialized)
		{
			lastPopGainTime = Find.TickManager.tickCount;
		}
	}
}
