using Verse;

namespace RimWorld;

public class FoodProperties
{
	public float nutrition = 5f;

	public FoodQuality quality;

	public int baseEatTicks = 500;

	public ThingDef origin;

	public bool isMeat;

	public ThoughtDef eatenDirectThought;

	public ThoughtDef eatenAsIngredientThought;

	public FoodPreferability aiPreference = FoodPreferability.OK;

	public EffecterDef eatEffect;

	public int ticksBeforeSpoil = 999999;

	public SoundDef soundEat;

	public FoodProperties()
	{
	}

	public FoodProperties(FoodQuality category, float nutrition)
	{
		if (category == FoodQuality.None)
		{
			Log.Error("You can't define a food with quality None");
		}
		quality = category;
		this.nutrition = nutrition;
	}
}
