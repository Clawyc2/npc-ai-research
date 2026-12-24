using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using Verse.AI;

namespace RimWorld;

public class WorkGiver_DoBill : WorkGiver
{
	private Dictionary<Thing, int> chosenIngThings = new Dictionary<Thing, int>();

	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForGroup(ThingRequestGroup.BuildingArtificial);

	public override PathMode PathMode => PathMode.InteractionSquare;

	public WorkGiver_DoBill(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing thing)
	{
		if (!(thing is Building_WorkTable building_WorkTable))
		{
			return null;
		}
		if (building_WorkTable.def != def.workTableDef)
		{
			return null;
		}
		if (!building_WorkTable.UsableNow)
		{
			return null;
		}
		if (!pawn.CanReserve(building_WorkTable, ReservationType.Use) || building_WorkTable.IsBurning() || building_WorkTable.IsForbidden(pawn.Faction))
		{
			return null;
		}
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(building_WorkTable))
		{
			Thing thing2 = Find.ThingGrid.ThingAt(item, EntityCategory.Item);
			if (thing2 != null)
			{
				return GenHaulAI.HaulAsideJobFor(pawn, thing2);
			}
		}
		Bill bill2 = null;
		foreach (Bill bill in building_WorkTable.billStack)
		{
			if (!bill.ShouldDoNow() || !bill.recipe.PawnSatisfiesSkillRequirements(pawn))
			{
				continue;
			}
			chosenIngThings.Clear();
			int num = 0;
			foreach (IngredientAmount ingNeed in bill.recipe.ingredients)
			{
				int num2 = ingNeed.count;
				do
				{
					Predicate<Thing> validator = (Thing t) => !t.IsForbidden(pawn.Faction) && pawn.CanReserve(t, ReservationType.Total) && bill.recipe.fixedIngredientFilter.Allows(t) && bill.ingredientFilter.Allows(t) && ingNeed.filter.Allows(t) && !chosenIngThings.ContainsKey(t) && t.IsSociallyProper(pawn);
					Thing thing3 = GenClosest.ClosestThingReachable(building_WorkTable.Position, ThingRequestFor(ingNeed.filter), PathMode.ClosestTouch, RegionTraverseParameters.For(pawn), bill.ingredientSearchRadius, validator);
					if (thing3 == null)
					{
						break;
					}
					int num3 = Mathf.Min(num2, thing3.stackCount);
					chosenIngThings.Add(thing3, num3);
					num2 -= num3;
				}
				while (num2 > 0);
				if (num2 > 0)
				{
					break;
				}
				num++;
			}
			if (num != bill.recipe.ingredients.Count)
			{
				continue;
			}
			bill2 = bill;
			break;
		}
		if (bill2 == null)
		{
			return null;
		}
		Job job = new Job(JobDefOf.DoBill, building_WorkTable);
		job.targetQueueB = new List<TargetPack>(chosenIngThings.Count);
		job.numToBring = new List<int>(chosenIngThings.Count);
		foreach (KeyValuePair<Thing, int> chosenIngThing in chosenIngThings)
		{
			job.targetQueueB.Add(chosenIngThing.Key);
			job.numToBring.Add(chosenIngThing.Value);
		}
		job.reportString = bill2.recipe.jobString;
		job.haulMode = HaulMode.ToCellNonStorage;
		job.bill = bill2;
		return job;
	}

	private ThingRequest ThingRequestFor(ThingFilter filter)
	{
		if (filter.AllowedThingDefs.Any((ThingDef def) => !def.alwaysHaulable))
		{
			return ThingRequest.ForGroup(ThingRequestGroup.HaulableEver);
		}
		return ThingRequest.ForGroup(ThingRequestGroup.HaulableAlways);
	}
}
