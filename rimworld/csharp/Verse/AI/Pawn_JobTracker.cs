using System;
using System.Collections.Generic;
using RimWorld;

namespace Verse.AI;

public class Pawn_JobTracker : Saveable
{
	private const int RecentJobQueueMaxLength = 10;

	private const int MaxRecentJobs = 10;

	protected Pawn pawn;

	public Job curJob;

	public JobDriver curDriver;

	private int jobsGivenThisTick;

	private Queue<int> jobsGivenRecentTicks = new Queue<int>();

	public Pawn_JobTracker(Pawn newPawn)
	{
		pawn = newPawn;
	}

	public virtual void ExposeData()
	{
		Scribe_Deep.LookDeep(ref curJob, "curJob");
		Scribe_Deep.LookDeep(ref curDriver, "curJobDriver", pawn);
	}

	public virtual void JobTrackerTick()
	{
		jobsGivenThisTick = 0;
		if (curDriver != null)
		{
			if (Find.TickManager.tickCount > curJob.maxDuration)
			{
				EndCurrentJob(JobCondition.Succeeded);
				return;
			}
			curDriver.DriverTick();
		}
		if (curJob == null)
		{
			TryFindAndStartJob();
		}
		jobsGivenRecentTicks.Enqueue(jobsGivenThisTick);
		if (jobsGivenRecentTicks.Count > 10)
		{
			jobsGivenRecentTicks.Dequeue();
		}
		int num = 0;
		foreach (int jobsGivenRecentTick in jobsGivenRecentTicks)
		{
			num += jobsGivenRecentTick;
		}
		if (num >= 10)
		{
			StartErrorRecoverJob(string.Concat(pawn, " started ", 10, " jobs in ", 10, " ticks."));
		}
	}

	private void TryFindAndStartJob()
	{
		if (pawn.Destroyed)
		{
			return;
		}
		if (pawn.jobs.curJob != null)
		{
			Log.Warning(string.Concat(pawn, " doing TryFindAndStartJob while still having job ", pawn.jobs.curJob));
		}
		if (!pawn.Incapacitated && pawn.holder == null)
		{
			pawn.thinker.mindState.lastJobTag = JobTag.NoTag;
			JobPackage jobPackage = null;
			try
			{
				jobPackage = pawn.thinker.ThinkNodeRoot.TryIssueJobPackage(pawn);
			}
			catch (Exception ex)
			{
				StartErrorRecoverJob(string.Concat(pawn, " threw exception while determining job: ", ex.ToString()));
				return;
			}
			pawn.thinker.mindState.lastJobGiver = jobPackage.finalNode;
			jobsGivenThisTick++;
			if (jobsGivenThisTick > 10)
			{
				StartErrorRecoverJob(string.Concat(pawn, " started 10 jobs in one tick."));
			}
			else
			{
				StartJob(jobPackage.job);
			}
		}
	}

	private void StartErrorRecoverJob(string message)
	{
		string text = ((curJob == null) ? "null" : curJob.ToString());
		Log.Error(message + " curJob=" + text);
		StartJob(new Job(JobDefOf.Wait, 300));
	}

	public void StartJob(Job newJob)
	{
		if (curJob != null)
		{
			Log.Warning(string.Concat(pawn, " starting job ", newJob, " while already having job ", curJob));
			EndCurrentJob(JobCondition.ForcedInterrupt);
		}
		if (newJob == null)
		{
			Log.Warning(string.Concat(pawn, " tried to start doing a null job."));
			return;
		}
		curJob = newJob;
		curDriver = curJob.MakeDriver(pawn);
		curDriver.StartJob();
	}

	public void EndCurrentJob(JobCondition condition)
	{
		if (curJob == null)
		{
			Log.Warning(string.Concat(pawn, " did EndCurrentJob without having a job. Not a huge deal, but sketchy."));
			return;
		}
		Job endingJob = curJob;
		curDriver.ended = true;
		curDriver.Cleanup(condition);
		curDriver = null;
		curJob = null;
		Find.Reservations.ReleaseAllClaimedBy(pawn);
		if (!pawn.Destroyed && pawn.carryHands != null && pawn.carryHands.CarriedThing != null)
		{
			pawn.carryHands.TryDropCarriedThing(pawn.Position, ThingPlaceMode.Near, out var _);
		}
		if (condition == JobCondition.PatherFailed || condition == JobCondition.Errored)
		{
			StartJob(new Job(JobDefOf.Wait, 250));
		}
		else
		{
			pawn.jobs.Notify_JobEnded(endingJob, condition);
		}
	}

	public virtual void Notify_JobEnded(Job endingJob, JobCondition condition)
	{
		if (condition == JobCondition.Succeeded && endingJob != null && endingJob.def != JobDefOf.Wait && !pawn.pather.Moving)
		{
			StartJob(new Job(JobDefOf.Wait, 1));
		}
		else
		{
			TryFindAndStartJob();
		}
	}

	public void StopAll()
	{
		if (curJob != null)
		{
			EndCurrentJob(JobCondition.Incompletable);
			curJob = null;
			curDriver = null;
		}
	}

	public void Notify_TuckedIntoBed(Building_Bed DropBed)
	{
		pawn.Position = DropBed.Position;
		pawn.Notify_Teleported();
		StartJob(new Job(JobDefOf.Sleep, new TargetPack(DropBed)));
	}

	public void Notify_DamageTaken(DamageInfo d)
	{
		if (curDriver != null)
		{
			curDriver.Notify_DamageTaken(d);
		}
	}
}
