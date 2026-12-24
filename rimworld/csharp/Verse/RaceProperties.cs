using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;

namespace Verse;

public class RaceProperties
{
	public const float DefaultPawnMoveTicks = 13f;

	public ThinkTreeDef thinkTree;

	public NameCategory nameCategory;

	public float walkSpeed = 1f;

	public bool isFlesh = true;

	public bool hasGenders = true;

	public bool hasStory;

	public bool humanoid;

	public bool mechanoid;

	public FoodQuality minFoodQuality;

	public DietType diet;

	public float hungerRate = 1f;

	public bool needsRest = true;

	public BodyDef body;

	public float bodySize = 1f;

	public float healthScale = 1f;

	public float meatAmountMultiplier = 1f;

	public DeathActionType deathActionType;

	public List<BiomeAnimalRecord> wildBiomes = new List<BiomeAnimalRecord>();

	public SoundDef soundWounded;

	public SoundDef soundDeath;

	public SoundDef soundAngry;

	public SoundDef soundCall;

	public IntRange soundCallIntervalRange = new IntRange(2000, 4000);

	public SoundDef soundMeleeHitPawn;

	public SoundDef soundMeleeHitBuilding;

	public SoundDef soundMeleeMiss;

	public ThingDef meatDef;

	public ThingDef corpseDef;

	public Action<Pawn> deathAction;

	public float baseMoveTicks_Cardinal;

	public float baseMoveTicks_Diagonal;

	public bool UsesEquipment => humanoid || mechanoid;

	public bool GloballyAware => humanoid || mechanoid;

	public bool CanUseTechnology => humanoid || mechanoid;

	public bool EatsFood => diet != DietType.NeverEats;

	public bool MakesFootprints => humanoid;

	public bool IsAnimal => !humanoid && isFlesh;

	public float FoodLevelWantEat
	{
		get
		{
			if (humanoid)
			{
				return 30f;
			}
			return 70f;
		}
	}

	public float MeatAmount => 90f * bodySize * meatAmountMultiplier;

	public bool CanEat(Thing t)
	{
		if (t.def.food == null)
		{
			return false;
		}
		if (minFoodQuality > t.def.food.quality)
		{
			return false;
		}
		if (diet != DietType.Omnivorous)
		{
			if (diet == DietType.Herbivorous && t.def.food.isMeat)
			{
				return false;
			}
			if (diet == DietType.Carnivorous && !t.def.food.isMeat)
			{
				return false;
			}
		}
		return true;
	}

	public void PostLoadSpecial()
	{
		float num = 1f / walkSpeed;
		baseMoveTicks_Cardinal = Mathf.RoundToInt(13f * num);
		baseMoveTicks_Diagonal = Mathf.RoundToInt(13f * num * 1.41f);
		if (deathActionType == DeathActionType.ExplodeFlame)
		{
			deathAction = delegate(Pawn p)
			{
				GenExplosion.DoExplosion(p.Position, 1.9f, DamageTypeDefOf.Flame, p);
			};
		}
	}
}
