using System;
using System.Collections.Generic;

namespace Verse.AI;

public class Toil : JobEndable
{
	public Pawn actor;

	public Action initAction;

	public Action tickAction;

	public List<Func<JobCondition>> endConditions = new List<Func<JobCondition>>();

	public List<Action> preTickActions;

	public List<Action> finishActions;

	public Action<DamageInfo> damageTakenAction;

	public ToilCompleteMode defaultCompleteMode = ToilCompleteMode.Instant;

	public int defaultDuration;

	public void Cleanup()
	{
		if (finishActions == null)
		{
			return;
		}
		foreach (Action finishAction in finishActions)
		{
			finishAction();
		}
	}

	public Pawn GetActor()
	{
		return actor;
	}

	public void AddFailCondition(Func<bool> newFailCondition)
	{
		endConditions.Add(() => newFailCondition() ? JobCondition.Incompletable : JobCondition.Ongoing);
	}

	public void AddEndCondition(Func<JobCondition> newEndCondition)
	{
		endConditions.Add(newEndCondition);
	}

	public void AddPreTickAction(Action newAct)
	{
		if (preTickActions == null)
		{
			preTickActions = new List<Action>();
		}
		preTickActions.Add(newAct);
	}

	public void AddFinishAction(Action newAct)
	{
		if (finishActions == null)
		{
			finishActions = new List<Action>();
		}
		finishActions.Add(newAct);
	}
}
