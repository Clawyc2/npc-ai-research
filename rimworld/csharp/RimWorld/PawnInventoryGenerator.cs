using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class PawnInventoryGenerator
{
	public static void GenerateWeaponFor(Pawn pawn)
	{
		if (pawn.kindDef.weaponTags == null || (!pawn.RaceProps.humanoid && !pawn.RaceProps.mechanoid))
		{
			return;
		}
		float weaponMoney = pawn.kindDef.moneyForWeapons.RandomInRange;
		IEnumerable<ThingDef> source = DefDatabase<ThingDef>.AllDefs.Where((ThingDef weapon) => weapon.equipmentType == EquipmentType.Primary && weapon.basePrice <= weaponMoney && weapon.canBeSpawningInventory && weapon.weaponTags != null && (pawn.Faction == null || pawn.Faction.def.techLevel.CanSpawnWithEquipmentFrom(weapon.techLevel)) && pawn.kindDef.weaponTags.Any((string tag) => weapon.weaponTags.Contains(tag)));
		if (source.Any())
		{
			ThingDef def = source.RandomElementByWeight((ThingDef w) => w.basePrice);
			Equipment newEq = (Equipment)ThingMaker.MakeThing(def);
			pawn.equipment.AddEquipment(newEq);
		}
	}

	public static void GiveAppropriateKeysTo(Pawn pawn)
	{
		if (pawn.inventory != null && pawn.Faction == Faction.OfColony && !pawn.inventory.container.Contains(ThingDefOf.DoorKey))
		{
			pawn.inventory.container.TryAdd(ThingMaker.MakeThing(ThingDefOf.DoorKey));
		}
	}

	public static void GenerateInventoryFor(Pawn p)
	{
		foreach (ThingAmount item in p.kindDef.fixedInventory)
		{
			Thing thing = ThingMaker.MakeThing(item.thingDef);
			thing.stackCount = item.count;
			p.inventory.container.TryAdd(thing);
		}
		if (p.kindDef.inventoryOptions == null)
		{
			return;
		}
		foreach (Thing item2 in p.kindDef.inventoryOptions.GenerateThings())
		{
			p.inventory.container.TryAdd(item2);
		}
	}
}
