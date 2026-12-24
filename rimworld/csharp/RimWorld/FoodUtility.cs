using System;
using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.AI;

namespace RimWorld;

public static class FoodUtility
{
	public static ThingDef RandomDroppableFoodDef()
	{
		return DefDatabase<ThingDef>.AllDefs.Where((ThingDef def) => def.category == EntityCategory.Item && def.IsFood && def.food.quality == FoodQuality.Raw && !def.food.isMeat).RandomElement();
	}

	public static float NutritionAvailableFromFor(Thing t, Pawn p)
	{
		if (t.def.IsFood && p.RaceProps.CanEat(t))
		{
			return t.def.food.nutrition * (float)t.stackCount;
		}
		if (p.RaceProps.CanUseTechnology && t is Building_NutrientPasteDispenser building_NutrientPasteDispenser && building_NutrientPasteDispenser.CanDispenseNow)
		{
			return 99999f;
		}
		return 0f;
	}

	public static Thing BestFoodInWorldFor(Pawn getter, Pawn eater)
	{
		FoodQuality minQuality = eater.def.race.minFoodQuality;
		if (eater.RaceProps.humanoid && eater.food.Food.CurHungerLevel < HungerLevel.UrgentlyHungry)
		{
			minQuality = FoodQuality.MealAwful;
		}
		Predicate<Thing> predicate = (Thing t) => (t.def.food.quality >= minQuality && eater.RaceProps.CanEat(t) && !t.IsForbidden(getter.Faction) && t.EdibleNow && t.IsSociallyProper(getter) && getter.AwareOf(t) && getter.CanReserve(t, ReservationType.Total)) ? true : false;
		IEnumerable<Thing> searchSet;
		ThingRequest thingReq;
		if (eater.RaceProps.minFoodQuality == FoodQuality.Plant)
		{
			searchSet = Find.Map.listerThings.ThingsInGroup(ThingRequestGroup.Edible);
			thingReq = ThingRequest.ForGroup(ThingRequestGroup.Edible);
		}
		else
		{
			searchSet = Find.Map.listerThings.ThingsInGroup(ThingRequestGroup.EdibleNotPlant);
			thingReq = ThingRequest.ForGroup(ThingRequestGroup.EdibleNotPlant);
		}
		if (eater.RaceProps.humanoid)
		{
			Func<Thing, int> priorityGetter = (Thing t) => (int)((t.def.food.aiPreference == FoodPreferability.DesperateOnly) ? ((FoodQuality)(-1)) : t.def.food.quality);
			return GenClosest.ClosestThingReachablePrioritized(getter.Position, searchSet, PathMode.ClosestTouch, RegionTraverseParameters.For(getter), predicate, priorityGetter);
		}
		Predicate<Thing> validator = predicate;
		return GenClosest.ClosestThingReachable(getter.Position, thingReq, PathMode.ClosestTouch, RegionTraverseParameters.For(getter), 9999f, validator);
	}

	public static Thing BestFoodSourceFor(Pawn getter, Pawn eater, bool fullDispensersOnly = true)
	{
		Thing thing = BestFoodInWorldFor(getter, eater);
		if (getter.RaceProps.CanUseTechnology && (thing == null || thing.def.food.quality < FoodQuality.MealAwful))
		{
			Predicate<Thing> predicate = delegate(Thing t)
			{
				if (!t.IsSociallyProper(getter))
				{
					return false;
				}
				Building_NutrientPasteDispenser building_NutrientPasteDispenser2 = (Building_NutrientPasteDispenser)t;
				if (!building_NutrientPasteDispenser2.InteractionCell.Standable())
				{
					return false;
				}
				if (t.IsForbidden(getter.Faction))
				{
					return false;
				}
				if (!building_NutrientPasteDispenser2.Powered)
				{
					return false;
				}
				return (!fullDispensersOnly || building_NutrientPasteDispenser2.HasFoodInHopper) ? true : false;
			};
			Predicate<Thing> validator = predicate;
			Building_NutrientPasteDispenser building_NutrientPasteDispenser = (Building_NutrientPasteDispenser)GenClosest.ClosestThingReachable(getter.Position, ThingRequest.ForDef(ThingDefOf.NutrientPasteDispenser), PathMode.InteractionSquare, RegionTraverseParameters.For(getter), 9999f, validator);
			if (building_NutrientPasteDispenser != null)
			{
				return building_NutrientPasteDispenser;
			}
		}
		return thing;
	}

	public static string HumanName(this FoodQuality q)
	{
		return q switch
		{
			FoodQuality.None => "NoneQuality".Translate(), 
			FoodQuality.Plant => "PlantQuality".Translate(), 
			FoodQuality.Raw => "RawQuality".Translate(), 
			FoodQuality.MealAwful => "MealAwfulQuality".Translate(), 
			FoodQuality.MealSimple => "MealSimpleQuality".Translate(), 
			FoodQuality.MealFine => "MealFineQuality".Translate(), 
			FoodQuality.MealLavish => "MealLavishQuality".Translate(), 
			_ => "Food quality error", 
		};
	}

	public static string HumanName(this DietType dt)
	{
		return dt switch
		{
			DietType.NeverEats => "NeverEats".Translate(), 
			DietType.Omnivorous => "Omnivorous".Translate(), 
			DietType.Herbivorous => "Herbivorous".Translate(), 
			DietType.Carnivorous => "Carnivorous".Translate(), 
			_ => "Diet error", 
		};
	}
}
