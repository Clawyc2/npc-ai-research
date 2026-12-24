using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse.AI;

namespace Verse;

public static class PawnGenerator
{
	public static IEnumerable<DamageTypeDef> OldInjuryDamageTypes
	{
		get
		{
			yield return DamageTypeDefOf.Bullet;
			yield return DamageTypeDefOf.Scratch;
			yield return DamageTypeDefOf.Bite;
			yield return DamageTypeDefOf.Stab;
		}
	}

	public static Pawn GeneratePawn(string kindDefName, Faction faction)
	{
		return GeneratePawn(PawnKindDef.Named(kindDefName), faction);
	}

	public static Pawn GeneratePawn(PawnKindDef kindDef, Faction faction)
	{
		Pawn pawn = (Pawn)ThingMaker.MakeThing(kindDef.race);
		pawn.kindDef = kindDef;
		pawn.SetFactionDirect(faction);
		pawn.thinker = new Pawn_Thinker(pawn);
		if (pawn.RaceProps.humanoid || pawn.RaceProps.mechanoid)
		{
			pawn.equipment = new Pawn_EquipmentTracker(pawn);
			pawn.carryHands = new Pawn_CarryHands(pawn);
		}
		if (pawn.RaceProps.humanoid)
		{
			pawn.apparel = new Pawn_ApparelTracker(pawn);
			pawn.ownership = new Pawn_Ownership(pawn);
			pawn.skills = new Pawn_SkillTracker(pawn);
			pawn.talker = new Pawn_TalkTracker(pawn);
			pawn.carryHands = new Pawn_CarryHands(pawn);
			pawn.psychology = new Pawn_PsychologyTracker(pawn);
			pawn.story = new Pawn_StoryTracker(pawn);
			pawn.workSettings = new Pawn_WorkSettings(pawn);
		}
		else
		{
			pawn.caller = new Pawn_CallTracker(pawn);
		}
		if (pawn.RaceProps.EatsFood)
		{
			pawn.food = new Pawn_FoodTracker(pawn);
		}
		if (pawn.RaceProps.needsRest)
		{
			pawn.rest = new Pawn_RestTracker(pawn);
		}
		if (pawn.RaceProps.hasGenders)
		{
			if (Rand.Value < 0.5f)
			{
				pawn.gender = Gender.Male;
			}
			else
			{
				pawn.gender = Gender.Female;
			}
		}
		else
		{
			pawn.gender = Gender.Sexless;
		}
		pawn.age = RandomAgeFor(pawn);
		pawn.health = pawn.healthTracker.MaxHealth;
		float t = Mathf.Clamp(Mathf.InverseLerp(20f, 80f, pawn.age), 0f, 1f);
		float num = Mathf.Lerp(0.05f, 0.8f, t);
		if (Rand.Value < num && pawn.RaceProps.humanoid)
		{
			ApplyOldWound(pawn);
		}
		if (pawn.RaceProps.hasStory)
		{
			pawn.story.skinColor = PawnSkinColors.RandomSkinColor();
			pawn.story.crownType = ((Rand.Value < 0.5f) ? CrownType.Average : CrownType.Narrow);
			pawn.story.headGraphicPath = GraphicDatabase_Head.GetHeadRandom(pawn.gender, pawn.story.skinColor, pawn.story.crownType).graphicPath;
			pawn.story.hairColor = PawnHairColors.RandomHairColor(pawn.story.skinColor);
			PawnBioGenerator.GiveAppropriateBioTo(pawn, faction.def);
			pawn.story.hairDef = PawnHairChooser.RandomHairDefFor(pawn, faction.def);
			pawn.story.MakeSkillsFromBackstory();
			GiveRandomTraitsTo(pawn);
		}
		PawnInventoryGenerator.GiveAppropriateKeysTo(pawn);
		PawnInventoryGenerator.GenerateWeaponFor(pawn);
		PawnInventoryGenerator.GenerateInventoryFor(pawn);
		PawnApparelGenerator.GenerateStartingApparelFor(pawn);
		pawn.AddAndRemoveComponentsAsAppropriate();
		return pawn;
	}

	private static int RandomAgeFor(Pawn pawn)
	{
		if (pawn.RaceProps.humanoid)
		{
			switch (Rand.RangeInclusive(1, 12))
			{
			case 1:
				return Rand.Range(15, 20);
			case 2:
				return Rand.Range(18, 25);
			case 3:
				return Rand.Range(21, 30);
			case 4:
				return Rand.Range(21, 30);
			case 5:
				return Rand.Range(21, 30);
			case 6:
				return Rand.Range(31, 40);
			case 7:
				return Rand.Range(31, 40);
			case 8:
				return Rand.Range(31, 40);
			case 9:
				return Rand.Range(41, 50);
			case 10:
				return Rand.Range(41, 50);
			case 11:
				return Rand.Range(51, 60);
			case 12:
				return Rand.Range(61, 70);
			default:
				Log.Warning("Didn't get age for " + pawn);
				return 19;
			}
		}
		return Rand.Range(1, 10);
	}

	public static int RandomTraitDegree(TraitDef traitDef)
	{
		if (traitDef.degreeDatas.Count == 1)
		{
			return traitDef.degreeDatas[0].degree;
		}
		return traitDef.degreeDatas.RandomElementByWeight((TraitDegreeData dd) => dd.Commonality).degree;
	}

	private static void GiveRandomTraitsTo(Pawn pawn)
	{
		if (pawn.story == null)
		{
			return;
		}
		int num = Rand.RangeInclusive(1, 2);
		while (pawn.story.traits.allTraits.Count < num)
		{
			TraitDef traitDef = DefDatabase<TraitDef>.AllDefsListForReading.RandomElementByWeight((TraitDef tr) => tr.commonality);
			if (!pawn.story.traits.HasTrait(traitDef))
			{
				Trait trait = new Trait(traitDef);
				trait.degree = RandomTraitDegree(trait.def);
				pawn.story.traits.GainTrait(trait);
			}
		}
	}

	public static void ApplyOldWound(Pawn pawn)
	{
		DamageTypeDef damage = OldInjuryDamageTypes.RandomElement();
		Injury injury = new Injury();
		injury.body = pawn.def.race.body;
		injury.damage = Rand.Range(2, 6);
		injury.isOld = true;
		injury.oldDamageThreshold = injury.damage;
		injury.Part = (from x in pawn.healthTracker.bodyModel.GetNotMissingParts()
			where x.depth == BodyPartDepth.Outside && !Mathf.Approximately(x.def.oldInjuryBaseChance, 0f)
			select x).RandomElement();
		if (pawn.healthTracker.bodyModel.GetHealth(injury.Part) > injury.damage)
		{
			pawn.healthTracker.bodyModel.AddOrHealInjury(injury, damage, pawn);
		}
	}
}
