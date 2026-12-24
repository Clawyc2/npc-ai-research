using UnityEngine;
using Verse;
using Verse.AI;

namespace RimWorld;

public class Toils_Heal
{
	public static Toil PickupMedicine(TargetIndex ind, Pawn injured)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			Thing thing = curJob.GetTarget(ind).Thing;
			int count = Mathf.Min(b: curJob.maxNumToCarry = injured.healthTracker.MedicineCountToFullyHeal, a: thing.stackCount);
			actor.carryHands.TryStartCarry(thing, count);
			actor.jobs.curJob.targetB = actor.carryHands.CarriedThing;
		};
		toil.defaultCompleteMode = ToilCompleteMode.Instant;
		return toil;
	}

	public static Toil ApplyMedicine(Pawn injured)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Thing thing = actor.jobs.curJob.targetB.Thing;
			injured.healthTracker.ApplyMedicine(thing, actor);
		};
		toil.defaultCompleteMode = ToilCompleteMode.Instant;
		return toil;
	}
}
