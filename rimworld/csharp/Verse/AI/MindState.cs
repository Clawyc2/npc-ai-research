using RimWorld;

namespace Verse.AI;

public class MindState : Saveable
{
	public Pawn pawn;

	private SanityState sanityStateInt;

	public JobTag lastJobTag;

	public ThinkNode lastJobGiver;

	public WorkTypeDef lastGivenWorkType;

	public PawnDuty duty;

	public Thing enemyTarget;

	public int lastEngageTargetTick;

	public Pawn closeThreat;

	public int lastCloseThreatHarmTime;

	public bool IsAggressive
	{
		get
		{
			if (Sanity == SanityState.Psychotic)
			{
				return true;
			}
			if (enemyTarget != null)
			{
				return true;
			}
			if (pawn.CurJob != null && pawn.CurJob.def == JobDefOf.AttackMelee)
			{
				return true;
			}
			return false;
		}
	}

	public SanityState Sanity
	{
		get
		{
			return sanityStateInt;
		}
		set
		{
			if (sanityStateInt != value)
			{
				Find.ListerPawns.Notify_SanityStateChanged(pawn, value);
				if (pawn.psychology != null)
				{
					pawn.psychology.thoughts.Notify_SanityStateChanged();
				}
				if (value == SanityState.Psychotic && pawn.caller != null)
				{
					pawn.caller.Notify_BecamePsychotic();
				}
				sanityStateInt = value;
			}
		}
	}

	public bool IsIdle
	{
		get
		{
			if (pawn.Incapacitated)
			{
				return false;
			}
			if (!pawn.SpawnedInWorld)
			{
				return false;
			}
			return lastJobTag == JobTag.Idle;
		}
	}

	public MindState(Pawn pawn)
	{
		this.pawn = pawn;
	}

	public void Reset()
	{
		Sanity = SanityState.Normal;
		lastJobTag = JobTag.NoTag;
		lastJobGiver = null;
		lastGivenWorkType = null;
		duty = null;
		enemyTarget = null;
		closeThreat = null;
		lastCloseThreatHarmTime = 0;
	}

	public void ExposeData()
	{
		if (enemyTarget != null && enemyTarget.Destroyed)
		{
			enemyTarget = null;
		}
		Scribe_Values.LookValue(ref sanityStateInt, "sanityState", SanityState.Normal);
		Scribe_Values.LookValue(ref lastJobTag, "lastJobTag", JobTag.NoTag);
		Scribe_Values.LookValue(ref lastEngageTargetTick, "lastEngageTargetTick", 0);
		Scribe_Deep.LookDeep(ref duty, "duty");
		Scribe_References.LookReference(ref enemyTarget, "enemyTarget");
		if (Scribe.mode == LoadSaveMode.PostLoadInit)
		{
			Find.ListerPawns.Notify_SanityStateChanged(pawn, sanityStateInt);
		}
	}

	public void Notify_WorkPriorityDisabled(WorkTypeDef wType)
	{
		if (lastJobGiver is JobGiver_WorkRoot && lastGivenWorkType == wType)
		{
			pawn.jobs.EndCurrentJob(JobCondition.ForcedInterrupt);
		}
	}

	internal void Notify_EngagedTarget()
	{
		lastEngageTargetTick = Find.TickManager.tickCount;
	}
}
