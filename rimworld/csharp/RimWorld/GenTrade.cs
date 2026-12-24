using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class GenTrade
{
	private const int MaxNumPeople = 4;

	private const int MinNumPeople = 2;

	private const int MaxNumGuns = 4;

	private const int MinNumGuns = 3;

	public static List<Thing> RandomTradeableList_Slaves()
	{
		List<Thing> list = new List<Thing>();
		int num = Rand.Range(2, 4);
		for (int i = 0; i < num; i++)
		{
			Faction faction = Find.FactionManager.AllFactionsVisible.Where((Faction fac) => fac != Faction.OfColony).RandomElement();
			Pawn item = PawnGenerator.GeneratePawn("Slave", faction);
			list.Add(item);
		}
		return list;
	}

	public static List<Thing> RandomTradeableList_Guns()
	{
		List<Thing> list = new List<Thing>();
		int num = Rand.Range(3, 4);
		for (int i = 0; i < num; i++)
		{
			Equipment item = (Equipment)ThingMaker.MakeThing(RandomTraderCarryGunDef());
			list.Add(item);
		}
		return list;
	}

	private static ThingDef RandomTraderCarryGunDef()
	{
		return DefDatabase<ThingDef>.AllDefs.Where((ThingDef t) => t.isGun && t.tradersCarry).RandomElement();
	}
}
