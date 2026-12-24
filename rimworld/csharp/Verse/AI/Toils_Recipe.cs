using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;

namespace Verse.AI;

public static class Toils_Recipe
{
	public static Toil DoRecipeWork()
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			float num = ((curJob.RecipeDef.workTimeSkillNeed != null) ? curJob.RecipeDef.workTimeSkillNeed.FactorFor(actor) : 1f);
			actor.jobs.curDriver.ticksLeftThisToil = (int)(curJob.RecipeDef.workAmount * num);
		};
		toil.defaultCompleteMode = ToilCompleteMode.Delay;
		toil.defaultDuration = 100;
		toil.WithEffect(() => toil.actor.CurJob.bill.recipe.workEffect, TargetIndex.A);
		toil.WithSustainer(() => toil.actor.CurJob.bill.recipe.sustainerSoundDef);
		return toil;
	}

	public static Toil FinishRecipeAndStartStoringProduct()
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			List<ThingDef> list = new List<ThingDef>();
			foreach (Thing item in curJob.placedTargets.Select((TargetPack tp) => tp.Thing))
			{
				item.Destroy();
				list.Add(item.def);
			}
			float num = ((curJob.RecipeDef.efficiencySkillNeed != null) ? curJob.RecipeDef.efficiencySkillNeed.FactorFor(actor) : 1f);
			List<Thing> list2 = new List<Thing>();
			if (curJob.RecipeDef.products != null)
			{
				foreach (ThingAmount product in curJob.RecipeDef.products)
				{
					Thing thing = ThingMaker.MakeThing(product.thingDef);
					thing.stackCount = Mathf.CeilToInt((float)product.count * num);
					if (thing is Meal meal)
					{
						foreach (ThingDef item2 in list)
						{
							meal.RegisterIngredient(item2);
						}
					}
					list2.Add(thing);
				}
			}
			if (curJob.RecipeDef.specialProducts != null)
			{
				foreach (SpecialProductType specialProduct in curJob.RecipeDef.specialProducts)
				{
					if (specialProduct == SpecialProductType.Butchery)
					{
						foreach (Thing item3 in ((Corpse)curJob.targetB.Thing).ButcherProducts(actor, num))
						{
							list2.Add(item3);
						}
					}
				}
			}
			if (curJob.RecipeDef.skillGains != null)
			{
				foreach (SkillGain skillGain in curJob.RecipeDef.skillGains)
				{
					actor.skills.Learn(skillGain.skill, skillGain.xp);
				}
			}
			((Building_WorkTable)curJob.GetTarget(TargetIndex.A).Thing).billStack.Notify_BillDone(curJob.bill);
			if (list2.Count == 0)
			{
				actor.jobs.EndCurrentJob(JobCondition.Succeeded);
			}
			else if (curJob.bill.storeMode == BillStoreMode.DropOnFloor)
			{
				for (int i = 0; i < list2.Count; i++)
				{
					if (!GenPlace.TryPlaceThing(list2[i], actor.Position, ThingPlaceMode.Near))
					{
						Log.Error(string.Concat(actor, " could not drop recipe product ", list2[i], " near ", actor.Position));
					}
				}
				actor.jobs.EndCurrentJob(JobCondition.Succeeded);
			}
			else
			{
				if (list2.Count > 1)
				{
					for (int j = 1; j < list2.Count; j++)
					{
						if (!GenPlace.TryPlaceThing(list2[j], actor.Position, ThingPlaceMode.Near))
						{
							Log.Error(string.Concat(actor, " could not drop recipe product ", list2[j], " near ", actor.Position));
						}
					}
				}
				list2[0].SetPositionDirect(actor.Position);
				if (StoreUtility.TryFindBestStoreCellFor(list2[0], StoragePriority.Unstored, actor.Faction, out var foundSquare))
				{
					actor.carryHands.TryStartCarry(list2[0]);
					curJob.targetB = foundSquare;
					curJob.targetA = list2[0];
					curJob.maxNumToCarry = 99999;
				}
				else
				{
					if (!GenPlace.TryPlaceThing(list2[0], actor.Position, ThingPlaceMode.Near))
					{
						Log.Error(string.Concat("Bill doer could not drop product ", list2[0], " near ", actor.Position));
					}
					actor.jobs.EndCurrentJob(JobCondition.Succeeded);
				}
			}
		};
		return toil;
	}
}
