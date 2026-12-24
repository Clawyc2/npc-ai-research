using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class CorpseDefMaker
{
	private const int DaysToStartRot = 5;

	private const int DaysToDessicate = 10;

	private const int RotDamagePerDay = 1;

	public static IEnumerable<ThingDef> ImpliedCorpseDefs()
	{
		foreach (ThingDef raceDef in DefDatabase<ThingDef>.AllDefs.ToList())
		{
			if (raceDef.category == EntityCategory.Pawn)
			{
				ThingDef d = new ThingDef
				{
					eType = EntityType.Corpse,
					thingClass = typeof(Corpse),
					category = EntityCategory.Item,
					selectable = true,
					tickerType = TickerType.Rare,
					altitudeLayer = AltitudeLayer.ItemImportant,
					flammability = 1f,
					soundBulletHit = SoundDef.Named("BulletImpactFlesh"),
					beauty = BeautyCategory.Hideous,
					alwaysHaulable = true,
					soundDrop = SoundDef.Named("Corpse_Drop"),
					pathCost = 15,
					inspectorTabs = 
					{
						typeof(ITab_Pawn_Health),
						typeof(ITab_Pawn_Gear)
					},
					comps = { CompProperties.Forbiddable }
				};
				CompProperties_Rottable rottable = new CompProperties_Rottable();
				d.defName = raceDef.defName + "_Corpse";
				d.label = "CorpseLabel".Translate(raceDef.label);
				d.description = "CorpseDesc".Translate(raceDef.label);
				d.maxHealth = raceDef.maxHealth;
				if (raceDef.race.isFlesh)
				{
					rottable.compClass = typeof(CompRottable);
					rottable.ticksToRotStart = 100000;
					rottable.ticksToDessicated = 200000;
					rottable.rotDamagePerDay = 1;
					d.comps.Add(rottable);
				}
				if (raceDef.race.humanoid)
				{
					XmlCrossRefLoader.RegisterListWantsCrossRef(d.storeCategories, "CorpsesHumanoid");
				}
				else if (!raceDef.race.isFlesh)
				{
					XmlCrossRefLoader.RegisterListWantsCrossRef(d.storeCategories, "CorpsesMechanoid");
				}
				else
				{
					XmlCrossRefLoader.RegisterListWantsCrossRef(d.storeCategories, "CorpsesAnimal");
				}
				raceDef.race.corpseDef = d;
				yield return d;
			}
		}
	}
}
