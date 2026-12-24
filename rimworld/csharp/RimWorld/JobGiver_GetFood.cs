using Verse;
using Verse.AI;

namespace RimWorld;

public class JobGiver_GetFood : ThinkNode_JobGiver
{
	protected override Job TryGiveTerminalJob(Pawn pawn)
	{
		Thing thing = FoodUtility.BestFoodSourceFor(pawn, pawn, fullDispensersOnly: false);
		if (thing == null)
		{
			return null;
		}
		if (thing is Building_NutrientPasteDispenser building_NutrientPasteDispenser && !building_NutrientPasteDispenser.HasFoodInHopper)
		{
			Building building = building_NutrientPasteDispenser.AdjacentReachableHopper(pawn);
			if (building == null)
			{
				thing = FoodUtility.BestFoodInWorldFor(pawn, pawn);
				if (thing == null)
				{
					return null;
				}
			}
			else if (building is SlotGroupParent sgp)
			{
				Job job = WorkGiver_CookFillHopper.HopperFillJobFor(pawn, sgp, null);
				if (job != null)
				{
					return job;
				}
				thing = FoodUtility.BestFoodInWorldFor(pawn, pawn);
				if (thing == null)
				{
					return null;
				}
			}
		}
		return new Job(JobDefOf.EatFood, thing);
	}
}
