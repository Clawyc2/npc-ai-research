using UnityEngine;
using Verse;

namespace RimWorld;

public class Pawn_FoodTracker : Saveable
{
	private Pawn pawn;

	private StatusLevel_Food pieceFood;

	public StatusLevel_Food Food => pieceFood;

	public float NutritionWanted => 100f - pieceFood.CurLevel;

	public Pawn_FoodTracker(Pawn pawn)
	{
		this.pawn = pawn;
		pieceFood = new StatusLevel_Food(pawn);
	}

	public int WillEatStackCountOf(ThingDef def)
	{
		return Mathf.RoundToInt(NutritionWanted / def.food.nutrition);
	}

	public void ExposeData()
	{
		Scribe_Deep.LookDeep(ref pieceFood, "pieceFood", pawn);
	}

	public void FoodTick()
	{
		pieceFood.StatusLevelInterval();
	}
}
