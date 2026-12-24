using System.Collections.Generic;
using RimWorld;
using Verse.AI;

namespace Verse;

public class PawnKindDef : Def
{
	public ThingDef race;

	public FactionDef defaultFactionType;

	public string backstoryCategory;

	public string standardBodyGraphicPath;

	public string dessicatedBodyGraphicPath;

	public bool isFighter;

	public float pointsCost = -1f;

	public float recruitDifficulty = 50f;

	public bool aiAvoidCover;

	public FloatRange fleeHealthThresholdRange = new FloatRange(-15f, 10f);

	public List<OutfitRecord> outfits = new List<OutfitRecord>();

	public FloatRange moneyForWeapons = FloatRange.zero;

	public List<string> weaponTags;

	public List<ThingAmount> fixedInventory = new List<ThingAmount>();

	public PawnInventoryOption inventoryOptions;

	public FloatRange startHealthPercentRange = FloatRange.one;

	public bool wildSpawn_spawnWild;

	public float wildSpawn_EcoSystemWeight = 1f;

	public IntRange wildSpawn_GroupSizeRange = IntRange.one;

	public SoundDef soundDeath;

	public SoundDef soundWounded;

	public PathingParameters pathParams = PathParameters.smart;

	public override IEnumerable<string> ConfigErrors()
	{
		foreach (string item in base.ConfigErrors())
		{
			yield return item;
		}
		if (race.race.humanoid)
		{
			if (outfits.Count == 0)
			{
				yield return "Humanoid PawnKind " + defName + " has no outfits.";
			}
			if (backstoryCategory.NullOrEmpty())
			{
				yield return "Humanoid PawnKind " + defName + " has no backstoryCategory.";
			}
		}
		if (recruitDifficulty > 100.001f)
		{
			yield return defName + " recruitDifficulty is greater than 100. 100 means impossible to recruit.";
		}
		if (pointsCost < 0f)
		{
			yield return defName + " has no pointsCost.";
		}
	}

	public static PawnKindDef Named(string defName)
	{
		return DefDatabase<PawnKindDef>.GetNamed(defName);
	}
}
