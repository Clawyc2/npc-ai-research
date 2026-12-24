using UnityEngine;
using Verse;
using Verse.AI;

namespace RimWorld;

public class Pawn_PsychologyTracker : Saveable
{
	public const float MentalBreakBaseThreshold = 10f;

	public const float MentalBreakMaxThreshold = 50f;

	protected const float MentalBreakChancePerInterval = 0.00083333335f;

	private Pawn pawn;

	private int tickOffset = Rand.Range(0, 149);

	public bool neverFleeIndividual;

	public ThoughtHandler thoughts;

	public PawnObserver observer;

	public PawnRecentMemory recentMemory;

	public StatusLevel_Mood mood;

	public StatusLevel_Environment environment;

	public StatusLevel_Openness openness;

	public float MentalBreakThreshold
	{
		get
		{
			float num = 10f;
			num += pawn.story.traits.TotalTraitsEffectOnStat(PawnStatDefOf.MentalBreakThreshold);
			return Mathf.Clamp(num, 0f, 50f);
		}
	}

	public float MentalBreakApproachingThreshold => MentalBreakThreshold + 10f;

	public float CurMood => mood.CurLevel;

	public bool MentalBreakImminent => CurMood < MentalBreakThreshold && pawn.MindState.Sanity == SanityState.Normal;

	public bool MentalBreakApproaching => !MentalBreakImminent && CurMood < MentalBreakApproachingThreshold && pawn.MindState.Sanity == SanityState.Normal;

	private float FleeThreshold
	{
		get
		{
			float lerpPct = (float)((pawn.thingIDNumber * 359827 >> 3) % 100) / 100f;
			return pawn.kindDef.fleeHealthThresholdRange.LerpThroughRange(lerpPct);
		}
	}

	public Pawn_PsychologyTracker()
	{
	}

	public Pawn_PsychologyTracker(Pawn newPawn)
	{
		pawn = newPawn;
		thoughts = new ThoughtHandler(pawn);
		observer = new PawnObserver(pawn);
		recentMemory = new PawnRecentMemory(pawn);
		mood = new StatusLevel_Mood(pawn);
		environment = new StatusLevel_Environment(pawn);
		openness = new StatusLevel_Openness(pawn);
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref neverFleeIndividual, "neverFleeIndividual", defaultValue: false);
		Scribe_Deep.LookDeep(ref thoughts, "thoughts", pawn);
		Scribe_Deep.LookDeep(ref mood, "mood", pawn);
		Scribe_Deep.LookDeep(ref environment, "environment", pawn);
		Scribe_Deep.LookDeep(ref openness, "openness", pawn);
		Scribe_Deep.LookDeep(ref recentMemory, "recentMemory", pawn);
	}

	public void PsychologyTick()
	{
		if (Find.TickManager.tickCount % 150 == tickOffset)
		{
			recentMemory.RecentMemoryInterval();
			thoughts.ThoughtInterval();
			observer.ObserverInterval();
			mood.StatusLevelInterval();
			environment.StatusLevelInterval();
			openness.StatusLevelInterval();
			if (MentalBreakImminent && !DebugSettings.forceNoMentalBreaks && Rand.Value < 0.125f && !pawn.Incapacitated && !pawn.Sleeping() && !pawn.IsInBed())
			{
				PsychologyUtility.TryDoMentalBreak(pawn);
			}
		}
	}

	public void Notify_DamageTaken(DamageInfo dinfo)
	{
		if (!neverFleeIndividual && pawn.MindState.Sanity == SanityState.Normal && dinfo.Def.externalViolence && (float)pawn.healthTracker.Health < (float)pawn.healthTracker.MaxHealth * FleeThreshold && pawn.Faction != Faction.OfColony && pawn.JailerFaction == null)
		{
			PsychologyUtility.TryDoMentalBreak(pawn, SanityState.PanicFlee);
		}
	}
}
