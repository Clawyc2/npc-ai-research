using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;

namespace Verse.AI;

public class Toils_Haul
{
	public static Toil StartCarryThing(TargetIndex haulableInd)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			Thing thing = curJob.GetTarget(haulableInd).Thing;
			if (!thing.SpawnedInWorld)
			{
				Log.Message(string.Concat(actor, " tried to start carry ", thing, " which isn't spawned."));
				actor.jobs.EndCurrentJob(JobCondition.Incompletable);
			}
			else if (thing.stackCount == 0)
			{
				Log.Message(string.Concat(actor, " tried to start carry ", thing, " which had stackcount 0."));
				actor.jobs.EndCurrentJob(JobCondition.Incompletable);
			}
			else
			{
				if (actor.jobs.curJob.maxNumToCarry <= 0)
				{
					Log.Error("Invalid maxNumToCarry: " + actor.jobs.curJob.maxNumToCarry + ", setting to 1. Job was " + actor.jobs.curJob);
					curJob.maxNumToCarry = 1;
				}
				int num = curJob.maxNumToCarry - actor.carryHands.container.TotalStackCount;
				int availableStackSpace = actor.carryHands.container.AvailableStackSpace;
				if (num > availableStackSpace)
				{
					num = availableStackSpace;
				}
				if (num > thing.stackCount)
				{
					num = thing.stackCount;
				}
				if (num > 0 && actor.carryHands.TryStartCarry(thing, num) && thing.SpawnedInWorld && Find.Reservations.IsReserved(thing, ReservationType.Total, actor.Faction))
				{
					Find.Reservations.Release(thing, ReservationType.Total, actor);
				}
				curJob.SetTarget(haulableInd, actor.carryHands.CarriedThing);
				actor.Reserve(actor.carryHands.CarriedThing, ReservationType.Total);
			}
		};
		return toil;
	}

	public static Toil JumpWithNextTargetInQueue(Toil gotoGetTargetToil, TargetIndex ind)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			List<TargetPack> targetQueue = curJob.GetTargetQueue(ind);
			if (targetQueue != null)
			{
				Thing thing = null;
				while (targetQueue.Count > 0 && thing == null)
				{
					thing = targetQueue[0].Thing;
					if (actor.carryHands.CarriedThing != null && actor.carryHands.CarriedThing.def != thing.def)
					{
						return;
					}
					targetQueue.RemoveAt(0);
					if (!GenAI.CanUseItem(actor, thing))
					{
						thing = null;
					}
				}
				if (thing != null)
				{
					curJob.SetTarget(ind, thing);
					actor.jobs.curDriver.JumpToToil(gotoGetTargetToil);
				}
			}
		};
		return toil;
	}

	public static Toil CheckForGetOpportunityDuplicate(Toil getHaulTargetToil, TargetIndex haulableTarget = TargetIndex.A)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			if (actor.carryHands.CarriedThing.def.stackLimit != 1)
			{
				int availableStackSpace = actor.carryHands.container.AvailableStackSpace;
				if (availableStackSpace > 0)
				{
					int num = curJob.maxNumToCarry - actor.carryHands.CarriedThing.stackCount;
					if (num > 0)
					{
						Thing thing = null;
						Predicate<Thing> validator = delegate(Thing t)
						{
							if (!t.SpawnedInWorld)
							{
								return false;
							}
							if (t.def != actor.carryHands.CarriedThing.def)
							{
								return false;
							}
							if (t.IsForbidden(actor.Faction))
							{
								return false;
							}
							if (t.IsInValidStorage())
							{
								return false;
							}
							return actor.CanReserve(t, ReservationType.Total) ? true : false;
						};
						thing = GenClosest.ClosestThingReachable(actor.Position, ThingRequest.ForGroup(ThingRequestGroup.HaulableAlways), PathMode.ClosestTouch, RegionTraverseParameters.For(actor), 8f, validator);
						if (thing != null)
						{
							curJob.SetTarget(haulableTarget, thing);
							actor.jobs.curDriver.SetNextToil(getHaulTargetToil);
							actor.jobs.curDriver.SetCompleteMode(ToilCompleteMode.Instant);
						}
					}
				}
			}
		};
		return toil;
	}

	public static Toil CarryHauledThingToCell(TargetIndex squareIndex)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			IntVec3 loc2 = toil.actor.jobs.curJob.GetTarget(squareIndex).Loc;
			toil.actor.pather.StartPath(loc2, PathMode.ClosestTouch);
		};
		toil.defaultCompleteMode = ToilCompleteMode.PatherArrival;
		toil.AddFailCondition(delegate
		{
			Pawn actor = toil.actor;
			IntVec3 loc = actor.jobs.curJob.GetTarget(squareIndex).Loc;
			return (actor.jobs.curJob.haulMode == HaulMode.ToCellStorage && !loc.IsValidStorageFor(actor.carryHands.CarriedThing)) ? true : false;
		});
		return toil;
	}

	public static Toil PlaceHauledThingInSquare(TargetIndex sqInd, Toil nextToilOnPlaceFail = null)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			IntVec3 loc = curJob.GetTarget(sqInd).Loc;
			Find.DesignationManager.RemoveAllDesignationsOn(actor.carryHands.CarriedThing);
			IntVec3 foundSquare;
			if (actor.carryHands.TryDropCarriedThing(loc, ThingPlaceMode.Direct, out var resultingThing))
			{
				if (curJob.def == JobDefOf.DoBill && resultingThing != null)
				{
					if (curJob.placedTargets == null)
					{
						curJob.placedTargets = new List<TargetPack>();
					}
					curJob.placedTargets.Add(resultingThing);
				}
			}
			else if (nextToilOnPlaceFail != null && StoreUtility.TryFindBestStoreCellFor(actor.carryHands.CarriedThing, StoragePriority.Unstored, actor.Faction, out foundSquare))
			{
				actor.CurJob.SetTarget(sqInd, foundSquare);
				actor.jobs.curDriver.SetNextToil(nextToilOnPlaceFail);
			}
			else
			{
				Job job = GenHaulAI.HaulAsideJobFor(actor, actor.carryHands.CarriedThing);
				if (job != null)
				{
					curJob.targetA = job.targetA;
					curJob.targetB = job.targetB;
					curJob.targetC = job.targetC;
					curJob.maxNumToCarry = job.maxNumToCarry;
					curJob.haulOpportunisticDuplicates = job.haulOpportunisticDuplicates;
					curJob.haulMode = job.haulMode;
					actor.jobs.curDriver.JumpToToil(nextToilOnPlaceFail);
				}
				else
				{
					Log.Error(string.Concat("Incomplete haul for ", actor, ": Could not find anywhere to put ", actor.carryHands.CarriedThing, " near ", actor.Position, ". Destroying. This should never happen!"));
					actor.carryHands.CarriedThing.Destroy();
				}
			}
		};
		return toil;
	}

	public static Toil CarryHauledThingToContainer()
	{
		Toil gotoDest = new Toil();
		gotoDest.initAction = delegate
		{
			gotoDest.actor.pather.StartPath(gotoDest.actor.jobs.curJob.targetB.Thing, PathMode.Touch);
		};
		gotoDest.AddFailCondition(delegate
		{
			Thing thing = gotoDest.actor.jobs.curJob.targetB.Thing;
			if (thing.Destroyed || thing.IsForbidden(gotoDest.actor.Faction))
			{
				return true;
			}
			if (thing is ThingContainerGiver thingContainerGiver)
			{
				ThingContainer container = thingContainerGiver.GetContainer();
				if (!container.CanAcceptAnyOf(gotoDest.actor.carryHands.CarriedThing))
				{
					return true;
				}
			}
			return false;
		});
		gotoDest.defaultCompleteMode = ToilCompleteMode.PatherArrival;
		return gotoDest;
	}

	public static Toil DepositHauledThingInContainer(TargetIndex ind)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			if (actor.carryHands.CarriedThing == null)
			{
				Log.Error(string.Concat(actor, " tried to place hauled thing in container but is not hauling anything."));
			}
			else if (!(curJob.GetTarget(ind).Thing is ThingContainerGiver thingContainerGiver))
			{
				Log.Error(string.Concat(actor, " could not deposit resources. Job was ", curJob));
				actor.jobs.EndCurrentJob(JobCondition.Errored);
			}
			else
			{
				int a = GenConstructUtility.AmountNeededByOf((Constructible)thingContainerGiver, actor.carryHands.CarriedThing.def);
				int stackCount = Mathf.Min(a, actor.carryHands.CarriedThing.stackCount);
				actor.carryHands.container.TransferToContainer(actor.carryHands.CarriedThing, thingContainerGiver.GetContainer(), stackCount);
			}
		};
		return toil;
	}

	public static Toil JumpToCarryToNextContainerIfPossible(Toil carryToContainerToil)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			if (actor.carryHands.CarriedThing != null && curJob.targetQueueB != null && curJob.targetQueueB.Count > 0)
			{
				Predicate<Thing> validator = delegate(Thing th)
				{
					if (!GenConstructUtility.CanConstruct(th, actor))
					{
						return false;
					}
					return ((Constructible)th).NeededResources().Any((ThingAmount need) => need.thingDef == actor.carryHands.CarriedThing.def) ? true : false;
				};
				Thing nextTarget = GenClosest.ClosestThingReachableGlobal(actor.Position, curJob.targetQueueB.Select((TargetPack targ) => targ.Thing), PathMode.Touch, RegionTraverseParameters.For(actor), 99999f, validator);
				if (nextTarget != null)
				{
					curJob.targetQueueB.RemoveAll((TargetPack targ) => targ.Thing == nextTarget);
					curJob.targetB = nextTarget;
					actor.jobs.curDriver.JumpToToil(carryToContainerToil);
				}
			}
		};
		return toil;
	}
}
