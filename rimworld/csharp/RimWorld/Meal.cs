using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Meal : ThingWithComponents
{
	private int age;

	private List<ThingDef> ingredients = new List<ThingDef>();

	public override bool EdibleNow => true;

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref age, "age", 0);
		Scribe_Collections.LookList(ref ingredients, "ingredients", LookMode.DefReference);
	}

	public void RegisterIngredient(ThingDef def)
	{
		ingredients.Add(def);
	}

	public override float Eaten(float nutritionWanted, Pawn eater)
	{
		if (eater.psychology != null)
		{
			foreach (ThingDef ingredient in ingredients)
			{
				if (ingredient.food.eatenAsIngredientThought != null)
				{
					eater.psychology.thoughts.TryGainThought(ingredient.food.eatenAsIngredientThought);
				}
			}
		}
		return base.Eaten(nutritionWanted, eater);
	}

	public override bool TryAbsorbStack(Thing other)
	{
		if (!(other is Meal meal))
		{
			return false;
		}
		float t = (float)other.stackCount / (float)(stackCount + other.stackCount);
		int num = Mathf.RoundToInt(Mathf.Lerp(age, meal.age, t));
		if (base.TryAbsorbStack(other))
		{
			age = num;
			foreach (ThingDef ingredient in meal.ingredients)
			{
				if (!ingredients.Contains(ingredient))
				{
					ingredients.Add(ingredient);
				}
			}
			return true;
		}
		return false;
	}

	public override Thing SplitOff(int count)
	{
		Meal meal = (Meal)base.SplitOff(count);
		if (meal == this)
		{
			return meal;
		}
		meal.age = age;
		foreach (ThingDef ingredient in ingredients)
		{
			meal.ingredients.Add(ingredient);
		}
		return meal;
	}

	public override void TickRare()
	{
		age += 250;
		if (age >= def.food.ticksBeforeSpoil)
		{
			Spoil();
		}
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetInspectString());
		stringBuilder.AppendLine("TimeToSpoil".Translate((def.food.ticksBeforeSpoil - age).TickstoDaysString()));
		stringBuilder.AppendLine("Ingredients".Translate() + ": ");
		foreach (ThingDef ingredient in ingredients)
		{
			stringBuilder.AppendLine("   -" + ingredient.label);
		}
		return stringBuilder.ToString();
	}

	private void Spoil()
	{
		Destroy();
	}
}
