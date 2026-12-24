using System;
using System.Collections.Generic;
using System.Linq;

namespace Verse.AI;

public abstract class JobDriver : Saveable, JobEndable
{
	public Pawn pawn;

	private List<Toil> toils = new List<Toil>();

	public List<Func<JobCondition>> globalFailConditions = new List<Func<JobCondition>>();

	private int curToilIndex = -1;

	private ToilCompleteMode curToilCompleteMode;

	public int ticksLeftThisToil = 99999;

	public bool ended;

	public int debugTicksSpentThisToil;

	private Toil lastStartedToil;

	protected Toil CurToil
	{
		get
		{
			if (curToilIndex < 0)
			{
				return null;
			}
			if (curToilIndex >= toils.Count)
			{
				return null;
			}
			return toils[curToilIndex];
		}
	}

	protected JobDef JDef => pawn.jobs.curJob.def;

	protected Job CurJob => pawn.jobs.curJob;

	protected TargetPack TargetA => pawn.jobs.curJob.targetA;

	protected Thing TargetThingA
	{
		get
		{
			return pawn.jobs.curJob.targetA.Thing;
		}
		set
		{
			pawn.jobs.curJob.targetA = value;
		}
	}

	protected Thing TargetThingB
	{
		get
		{
			return pawn.jobs.curJob.targetB.Thing;
		}
		set
		{
			pawn.jobs.curJob.targetB = value;
		}
	}

	protected IntVec3 TargetLocA => pawn.jobs.curJob.targetA.Loc;

	public JobDriver(Pawn pawn)
	{
		this.pawn = pawn;
	}

	public virtual string GetReport()
	{
		string reportString = JDef.reportString;
		Job curJob = CurJob;
		reportString = ((!curJob.targetA.HasThing) ? reportString.Replace("TargetA", "area") : reportString.Replace("TargetA", curJob.targetA.Thing.LabelShort));
		reportString = ((!curJob.targetB.HasThing) ? reportString.Replace("TargetB", "area") : reportString.Replace("TargetB", curJob.targetB.Thing.LabelShort));
		if (curJob.targetC.HasThing)
		{
			return reportString.Replace("TargetC", curJob.targetC.Thing.LabelShort);
		}
		return reportString.Replace("TargetC", "area");
	}

	protected abstract IEnumerable<Toil> MakeNewToils();

	public virtual void ExposeData()
	{
		Scribe_Values.LookValue(ref curToilIndex, "curToilIndex", 0, forceSave: true);
		Scribe_Values.LookValue(ref ticksLeftThisToil, "ticksLeftThisToil", 0);
		Scribe_Values.LookValue(ref curToilCompleteMode, "curToilCompleteMode", ToilCompleteMode.Undefined);
		if (Scribe.mode == LoadSaveMode.PostLoadInit)
		{
			SetupToils();
		}
	}

	public void Cleanup(JobCondition condition)
	{
		if (CurToil != null)
		{
			CurToil.Cleanup();
		}
	}

	public void StartJob()
	{
		SetupToils();
		BeginNextToil();
	}

	private void SetupToils()
	{
		toils.Clear();
		foreach (Toil item in MakeNewToils())
		{
			if (item.defaultCompleteMode == ToilCompleteMode.Undefined)
			{
				Log.Error("Toil has undefined complete mode.");
				item.defaultCompleteMode = ToilCompleteMode.Instant;
			}
			item.actor = pawn;
			toils.Add(item);
		}
	}

	public void DriverTick()
	{
		try
		{
			ticksLeftThisToil--;
			debugTicksSpentThisToil++;
			foreach (Func<JobCondition> item in CurToil.endConditions.Concat(globalFailConditions))
			{
				JobCondition jobCondition = item();
				if (jobCondition != 0)
				{
					EndJobWith(jobCondition);
					return;
				}
			}
			if (curToilCompleteMode == ToilCompleteMode.Delay)
			{
				if (ticksLeftThisToil <= 0)
				{
					BeginNextToil();
					return;
				}
			}
			else if (curToilCompleteMode == ToilCompleteMode.FinishedBusy && !pawn.stances.FullBodyBusy)
			{
				BeginNextToil();
				return;
			}
			if (curToilCompleteMode == ToilCompleteMode.Instant && debugTicksSpentThisToil > 300)
			{
				Log.Error(string.Concat(pawn, " had to be broken from frozen state. He was doing job ", CurJob, ", toilindex=", curToilIndex));
				BeginNextToil();
				return;
			}
			if (CurToil.preTickActions != null)
			{
				for (int i = 0; i < CurToil.preTickActions.Count; i++)
				{
					CurToil.preTickActions[i]();
				}
			}
			if (CurToil.tickAction != null)
			{
				CurToil.tickAction();
			}
		}
		catch (Exception ex)
		{
			Log.Error(string.Concat(pawn, " threw exception in JobDriver Tick: ", ex));
			EndJobWith(JobCondition.Errored);
		}
	}

	public void BeginNextToil()
	{
		if (lastStartedToil != null)
		{
			lastStartedToil.Cleanup();
		}
		curToilIndex++;
		lastStartedToil = CurToil;
		if (CurToil == null)
		{
			EndJobWith(JobCondition.Succeeded);
			return;
		}
		debugTicksSpentThisToil = 0;
		ticksLeftThisToil = CurToil.defaultDuration;
		curToilCompleteMode = CurToil.defaultCompleteMode;
		if (CurToil.initAction != null)
		{
			CurToil.initAction();
		}
		if (!ended && curToilCompleteMode == ToilCompleteMode.Instant)
		{
			BeginNextToil();
		}
	}

	public void EndJobWith(JobCondition condition)
	{
		if (condition == JobCondition.Ongoing)
		{
			Log.Warning("You can't end a job with Ongoing as the condition.");
		}
		if (!pawn.Destroyed)
		{
			pawn.jobs.EndCurrentJob(condition);
		}
	}

	public void SetNextToil(Toil to)
	{
		curToilIndex = toils.IndexOf(to) - 1;
	}

	public void SetCompleteMode(ToilCompleteMode compMode)
	{
		curToilCompleteMode = compMode;
	}

	public void JumpToToil(Toil to)
	{
		SetNextToil(to);
		SetCompleteMode(ToilCompleteMode.Instant);
	}

	public void Notify_PatherArrived()
	{
		if (curToilCompleteMode == ToilCompleteMode.PatherArrival)
		{
			BeginNextToil();
		}
	}

	public void Notify_DamageTaken(DamageInfo d)
	{
		if (CurToil.damageTakenAction != null)
		{
			CurToil.damageTakenAction(d);
		}
		if (CurJob.InterruptOnDamage(d))
		{
			EndJobWith(JobCondition.OptionalInterrupt);
		}
	}

	public void Notify_PatherFailed()
	{
		EndJobWith(JobCondition.PatherFailed);
	}

	public Pawn GetActor()
	{
		return pawn;
	}

	public void AddEndCondition(Func<JobCondition> newEndCondition)
	{
		globalFailConditions.Add(newEndCondition);
	}

	public void AddFailCondition(Func<bool> newFailCondition)
	{
		globalFailConditions.Add(() => newFailCondition() ? JobCondition.Incompletable : JobCondition.Ongoing);
	}
}
