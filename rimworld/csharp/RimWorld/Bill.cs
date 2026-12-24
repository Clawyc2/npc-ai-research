using System;
using Verse;

namespace RimWorld;

public class Bill : LoadReferenceable, Saveable
{
	public const int MaxIngredientSearchRadius = 9999;

	private string uniqueLoadID;

	public RecipeDef recipe;

	public BillRepeatMode repeatMode;

	public int repeatCount = 1;

	public int targetCount = 10;

	public bool suspended;

	public BillStoreMode storeMode = BillStoreMode.BestStockpile;

	public ThingFilter ingredientFilter;

	public float ingredientSearchRadius = 9999f;

	public bool deleted;

	public string Label => recipe.label;

	public string RepeatInfoText
	{
		get
		{
			if (repeatMode == BillRepeatMode.Forever)
			{
				return "Forever".Translate();
			}
			if (repeatMode == BillRepeatMode.RepeatCount)
			{
				return repeatCount + "x";
			}
			if (repeatMode == BillRepeatMode.TargetCount)
			{
				return "BillRepeatTargetCountShort".Translate(targetCount.ToString());
			}
			throw new InvalidOperationException();
		}
	}

	public Bill()
	{
	}

	public Bill(RecipeDef recipe)
	{
		this.recipe = recipe;
		ingredientFilter = new ThingFilter();
		ingredientFilter.CopyFrom(recipe.defaultIngredientFilter);
		uniqueLoadID = "Bill_" + Rand.Range(0, int.MaxValue);
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref uniqueLoadID, "uniqueLoadID");
		Scribe_Defs.LookDef(ref recipe, "recipe");
		Scribe_Values.LookValue(ref repeatCount, "repeatCount", 0);
		Scribe_Values.LookValue(ref targetCount, "targetCount", 0);
		Scribe_Values.LookValue(ref repeatMode, "repeatMode", BillRepeatMode.RepeatCount);
		Scribe_Values.LookValue(ref suspended, "suspended", defaultValue: false);
		Scribe_Values.LookValue(ref storeMode, "storeMode", BillStoreMode.DropOnFloor);
		Scribe_Values.LookValue(ref ingredientSearchRadius, "ingredientSearchRadius", 9999f);
		Scribe_Deep.LookDeep(ref ingredientFilter, "ingredientFilter");
	}

	public string GetUniqueLoadID()
	{
		return uniqueLoadID;
	}

	public bool ShouldDoNow()
	{
		if (suspended)
		{
			return false;
		}
		if (repeatMode == BillRepeatMode.Forever)
		{
			return true;
		}
		if (repeatMode == BillRepeatMode.RepeatCount)
		{
			return repeatCount > 0;
		}
		if (repeatMode == BillRepeatMode.TargetCount)
		{
			return Find.ResourceCounter.CountedAmount(recipe.products[0].thingDef) < targetCount;
		}
		throw new InvalidOperationException();
	}

	public override string ToString()
	{
		return recipe.label;
	}
}
