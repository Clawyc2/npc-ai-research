using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using Verse.AI;

namespace RimWorld;

public class Toils_Food
{
	public static Toil TakeMealFromDispenser(TargetIndex ind, Pawn eater)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			Building_NutrientPasteDispenser building_NutrientPasteDispenser = (Building_NutrientPasteDispenser)curJob.GetTarget(ind).Thing;
			Thing thing = (Meal)building_NutrientPasteDispenser.DispenseFood();
			if (thing == null)
			{
				actor.jobs.curDriver.EndJobWith(JobCondition.Incompletable);
			}
			else
			{
				actor.carryHands.TryStartCarry(thing);
				actor.jobs.curJob.targetA = actor.carryHands.CarriedThing;
			}
		};
		toil.defaultCompleteMode = ToilCompleteMode.Delay;
		toil.defaultDuration = Building_NutrientPasteDispenser.CollectDuration;
		return toil;
	}

	public static Toil PickupFoodAsNeeded(TargetIndex ind, Pawn eater)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			Thing thing = curJob.GetTarget(ind).Thing;
			int b = eater.food.WillEatStackCountOf(thing.def);
			int count = Mathf.Min(thing.stackCount, b);
			actor.carryHands.TryStartCarry(thing, count);
			if (thing != actor.carryHands.CarriedThing && Find.Reservations.ReserverOf(thing, actor.Faction) == actor)
			{
				Find.Reservations.Release(thing, ReservationType.Total, actor);
			}
			actor.jobs.curJob.targetA = actor.carryHands.CarriedThing;
		};
		toil.defaultCompleteMode = ToilCompleteMode.Instant;
		return toil;
	}

	public static Toil CarryFoodToChewSpot()
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Predicate<Thing> validator = delegate(Thing t)
			{
				if (t.def.eType != EntityType.Building_Chair)
				{
					return false;
				}
				if (!actor.CanReserve(t, ReservationType.Use))
				{
					return false;
				}
				return t.IsSociallyProper(actor) ? true : false;
			};
			Thing thing = GenClosest.ClosestThingReachable(actor.Position, ThingRequest.ForGroup(ThingRequestGroup.Building), PathMode.OnSquare, RegionTraverseParameters.For(actor), 20f, validator);
			IntVec3 intVec;
			if (thing != null)
			{
				intVec = thing.Position;
				Find.Reservations.TryReserve(actor, thing, ReservationType.Use);
			}
			else
			{
				intVec = RCellFinder.SpotToEatStandingNear(actor.Position);
			}
			Find.PawnDestinationManager.ReserveDestinationFor(actor, intVec);
			actor.pather.StartPath(intVec, PathMode.OnSquare);
		};
		toil.defaultCompleteMode = ToilCompleteMode.PatherArrival;
		return toil;
	}

	public static Toil PlaceFoodForEating(TargetIndex foodInd)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Thing myEdible = actor.carryHands.CarriedThing;
			if (!myEdible.EdibleNow)
			{
				Log.Message(string.Concat(actor, " tried to place food for eating but was carrying ", actor.carryHands.CarriedThing));
				actor.jobs.EndCurrentJob(JobCondition.Incompletable);
			}
			else if (myEdible.Destroyed)
			{
				actor.jobs.EndCurrentJob(JobCondition.Incompletable);
			}
			else
			{
				IntVec3 intVec = IntVec3.Invalid;
				for (int i = 0; i < 4; i++)
				{
					IntVec3 intVec2 = actor.Position + GenAdj.CardinalDirections[i];
					if (intVec2.HasItemSurface() && !(from t in Find.ThingGrid.ThingsAt(intVec2)
						where t.def == myEdible.def
						select t).Any())
					{
						intVec = intVec2;
						break;
					}
				}
				if (!intVec.IsValid)
				{
					List<IntVec3> list = GenAdj.CardinalDirections.InRandomOrder().Concat(GenAdj.CornerDirections.InRandomOrder()).ToList();
					list.Add(IntVec3.zero);
					for (int j = 0; j < list.Count; j++)
					{
						IntVec3 intVec3 = actor.Position + list[j];
						if (intVec3.Walkable() && !(from t in Find.ThingGrid.ThingsAt(intVec3)
							where t.def == myEdible.def
							select t).Any())
						{
							intVec = intVec3;
							break;
						}
					}
				}
				if (!intVec.IsValid)
				{
					Log.Error(string.Concat(actor, " could not eat: found no place spot near ", actor.Position, "."));
					actor.jobs.EndCurrentJob(JobCondition.Errored);
				}
				else if (!actor.carryHands.TryDropCarriedThing(intVec, ThingPlaceMode.Direct, out myEdible))
				{
					Log.Error(string.Concat(actor, " could not eat: food vanished when placed at ", intVec, "."));
					actor.jobs.EndCurrentJob(JobCondition.Errored);
				}
				else
				{
					actor.jobs.curJob.SetTarget(foodInd, myEdible);
					IntVec3 intVec4 = intVec - actor.Position;
					if (myEdible.def.rotatable && intVec4 != IntVec3.zero)
					{
						myEdible.rotation = IntRot.FromIntVec3(intVec4);
					}
				}
			}
		};
		toil.defaultCompleteMode = ToilCompleteMode.Instant;
		return toil;
	}

	public static Toil ChewFood(Pawn chewer, float durationMultiplier)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Thing thing = actor.CurJob.targetA.Thing;
			if (!thing.EdibleNow)
			{
				Log.Message(string.Concat(chewer, " tried to chew ", thing, " which is not EdibleNow."));
				chewer.jobs.EndCurrentJob(JobCondition.Incompletable);
			}
			else
			{
				actor.jobs.curDriver.ticksLeftThisToil = Mathf.RoundToInt((float)thing.def.food.baseEatTicks * durationMultiplier);
			}
		};
		toil.defaultCompleteMode = ToilCompleteMode.Delay;
		toil.FailOnDestroyedOrForbidden(TargetIndex.A);
		toil.WithEffect(() => toil.actor.jobs.curJob.targetA.Thing.def.food.eatEffect, TargetIndex.A);
		toil.WithSustainer(() => (!chewer.RaceProps.humanoid) ? null : toil.actor.CurJob.targetA.Thing.def.food.soundEat);
		return toil;
	}

	public static Toil FinishChewing(Pawn eater)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Thing thing = actor.jobs.curJob.targetA.Thing;
			if (actor.psychology != null && !thing.Position.HasItemSurface())
			{
				actor.psychology.thoughts.TryGainThought(ThoughtDef.Named("AteWithoutTable"));
			}
			eater.food.Food.FinishEating(thing);
		};
		toil.defaultCompleteMode = ToilCompleteMode.Instant;
		return toil;
	}
}
