using System.Collections.Generic;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace RimWorld;

public class Building_NutrientPasteDispenser : Building
{
	private CompPowerTrader powerComp;

	public static int CollectDuration = 50;

	public bool CanDispenseNow => powerComp.PowerOn && HasFoodInHopper;

	public bool Powered => powerComp.PowerOn;

	public bool HasFoodInHopper => FoodInHopper != null;

	private Thing FoodInHopper
	{
		get
		{
			ThingDef thingDef = ThingDef.Named("Hopper");
			foreach (IntVec3 item in GenAdj.AdjacentSquaresCardinal(this))
			{
				Thing thing = null;
				Thing thing2 = null;
				foreach (Thing item2 in Find.ThingGrid.ThingsAt(item))
				{
					if (item2.def.IsFood)
					{
						thing = item2;
					}
					if (item2.def == thingDef)
					{
						thing2 = item2;
					}
				}
				if (thing != null && thing2 != null)
				{
					return thing;
				}
			}
			return null;
		}
	}

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		powerComp = GetComp<CompPowerTrader>();
	}

	public Building AdjacentReachableHopper(Pawn reacher)
	{
		ThingDef thingDef = ThingDef.Named("Hopper");
		foreach (IntVec3 item in GenAdj.AdjacentSquaresCardinal(this))
		{
			Building building = Find.BuildingGrid.BuildingAt(item);
			if (building != null && building.def == thingDef && reacher.CanReach(building, PathMode.Touch))
			{
				return (Building_Storage)building;
			}
		}
		return null;
	}

	public Thing DispenseFood()
	{
		if (!CanDispenseNow)
		{
			return null;
		}
		int num = def.building.foodCostPerDispense;
		if (Find.ResearchManager.IsFinished(ResearchProjectDef.Named("NutrientResynthesis")))
		{
			num--;
		}
		int num2 = 0;
		List<ThingDef> list = new List<ThingDef>();
		Thing foodInHopper = FoodInHopper;
		do
		{
			int num3 = Mathf.Min(foodInHopper.stackCount, num);
			num2 += num3;
			list.Add(foodInHopper.def);
			foodInHopper.SplitOff(num3);
			if (num2 >= num)
			{
				break;
			}
			foodInHopper = FoodInHopper;
		}
		while (foodInHopper != null);
		def.building.soundDispense.PlayOneShot(base.Position);
		Meal meal = (Meal)ThingMaker.MakeThing(ThingDef.Named("MealNutrientPaste"));
		foreach (ThingDef item in list)
		{
			meal.RegisterIngredient(item);
		}
		return meal;
	}
}
