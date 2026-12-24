using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class MeatDefMaker
{
	public static IEnumerable<ThingDef> ImpliedMeatDefs()
	{
		foreach (ThingDef sourceDef in DefDatabase<ThingDef>.AllDefs.ToList())
		{
			if (sourceDef.category != EntityCategory.Pawn)
			{
				continue;
			}
			if (!sourceDef.race.isFlesh)
			{
				XmlCrossRefLoader.RegisterObjectWantsCrossRef(sourceDef.race, "meatDef", "Metal");
				continue;
			}
			ThingDef d = new ThingDef();
			d.resourceReadoutPriority = ResourceCountPriority.Middle;
			d.category = EntityCategory.Item;
			d.thingClass = typeof(ThingWithComponents);
			d.useStandardHealth = true;
			d.selectable = true;
			d.maxHealth = 100;
			d.altitudeLayer = AltitudeLayer.Item;
			d.stackLimit = 75;
			d.comps.Add(CompProperties.Forbiddable);
			d.beauty = BeautyCategory.Ugly;
			d.alwaysHaulable = true;
			d.drawGUIOverlay = true;
			d.rotatable = false;
			d.pathCost = 15;
			d.eType = EntityType.Item;
			d.description = "MeatDesc".Translate(sourceDef.label);
			d.useStandardHealth = true;
			d.maxHealth = 50;
			XmlCrossRefLoader.RegisterListWantsCrossRef(d.storeCategories, "MeatRaw");
			d.food = new FoodProperties(FoodQuality.Raw, 10f);
			d.food.isMeat = true;
			d.food.eatEffect = EffecterDef.Named("EatMeat");
			d.food.soundEat = SoundDef.Named("RawMeat_Eat");
			if (sourceDef.race.humanoid)
			{
				XmlCrossRefLoader.RegisterObjectWantsCrossRef(d.food, "eatenDirectThought", "AteHumanoidMeatDirect");
				XmlCrossRefLoader.RegisterObjectWantsCrossRef(d.food, "eatenAsIngredientThought", "AteHumanoidMeatAsIngredient");
			}
			else
			{
				XmlCrossRefLoader.RegisterObjectWantsCrossRef(d.food, "eatenDirectThought", "AteRawFood");
			}
			if (sourceDef.race.humanoid)
			{
				d.texturePath = "Things/Item/Resource/MeatFoodRaw/MeatHuman";
			}
			else if (sourceDef.race.bodySize < 0.7f)
			{
				d.texturePath = "Things/Item/Resource/MeatFoodRaw/MeatSmall";
			}
			else
			{
				d.texturePath = "Things/Item/Resource/MeatFoodRaw/MeatBig";
			}
			if (sourceDef.race.humanoid)
			{
				d.food.aiPreference = FoodPreferability.DesperateOnly;
			}
			d.defName = sourceDef.defName + "_Meat";
			d.label = "MeatLabel".Translate(sourceDef.label);
			d.food.origin = sourceDef;
			sourceDef.race.meatDef = d;
			yield return d;
		}
	}
}
