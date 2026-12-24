using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

internal class WorkGiver_CookFillHopper : WorkGiver
{
	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForDef(ThingDef.Named("Hopper"));

	public override PathMode PathMode => PathMode.ClosestTouch;

	public WorkGiver_CookFillHopper(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing thing)
	{
		if (!(thing is SlotGroupParent sgp))
		{
			return null;
		}
		if (!pawn.CanReserve(thing.Position, ReservationType.Store))
		{
			return null;
		}
		int num = 0;
		ThingDef extantFoodDef = null;
		List<Thing> list = Find.ThingGrid.ThingsListAt(thing.Position);
		for (int i = 0; i < list.Count; i++)
		{
			Thing thing2 = list[i];
			if (thing2.def.IsFood)
			{
				extantFoodDef = thing2.def;
				num += thing2.stackCount;
			}
		}
		if (num > 25)
		{
			JobFailReason.Is("AlreadyFilledLower".Translate());
			return null;
		}
		return HopperFillJobFor(pawn, sgp, extantFoodDef);
	}

	public static Job HopperFillJobFor(Pawn pawn, SlotGroupParent sgp, ThingDef extantFoodDef)
	{
		Building building = sgp as Building;
		if (!pawn.CanReserveAndReach(building.Position, ReservationType.Store, PathMode.Touch))
		{
			return null;
		}
		IEnumerable<Thing> enumerable = ((extantFoodDef != null) ? Find.Map.listerThings.ThingsOfDef(extantFoodDef) : Find.Map.listerThings.ThingsInGroup(ThingRequestGroup.HaulableAlways));
		foreach (Thing item in enumerable)
		{
			if (!item.def.IsFood || item.def.food.quality > FoodQuality.Raw || (extantFoodDef != null && item.def != extantFoodDef) || !GenHaulAI.PawnCanAutomaticallyHaul(pawn, item) || !Find.SlotGroupManager.SlotGroupAt(building.Position).Settings.AllowedToAccept(item))
			{
				continue;
			}
			StoragePriority storagePriority = GenHaulAI.StoragePriorityAtFor(item.Position, item);
			if (storagePriority < sgp.GetSlotGroup().Settings.priority)
			{
				Job job = GenHaulAI.HaulMaxNumToSquareJob(pawn, item, building.Position);
				if (job != null)
				{
					return job;
				}
			}
		}
		return null;
	}
}
