using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class TradeSession
{
	private const int DroppedCommodityStackSize = 75;

	public static TradeShip trader;

	public static Pawn playerNegotiator;

	public static TradeSessionThings things;

	private static Dictionary<ThingDef, int> launchableAmounts = new Dictionary<ThingDef, int>();

	private static Dictionary<ThingDef, int> droppingAmounts = new Dictionary<ThingDef, int>();

	public static CommodityDeal curDeal = new CommodityDeal();

	public static bool Active => trader != null;

	public static int SilverFinalPlayer => AmountPlayerTotal(ThingDefOf.Silver);

	public static int SilverFinalTrader => trader.Silver - AmountDropping(ThingDefOf.Silver);

	public static void SetupFor(TradeShip newTrader)
	{
		trader = newTrader;
		playerNegotiator = null;
		curDeal = new CommodityDeal();
		things = new TradeSessionThings(trader);
		droppingAmounts.Clear();
		launchableAmounts.Clear();
		foreach (ThingDef item in DefDatabase<ThingDef>.AllDefs.Where((ThingDef def) => def.CountAsResource))
		{
			launchableAmounts.Add(item, 0);
		}
		foreach (Thing allLaunchableThing in TradeUtility.AllLaunchableThings)
		{
			if (allLaunchableThing.def.CountAsResource)
			{
				Dictionary<ThingDef, int> dictionary;
				Dictionary<ThingDef, int> dictionary2 = (dictionary = launchableAmounts);
				ThingDef def2;
				ThingDef key = (def2 = allLaunchableThing.def);
				int num = dictionary[def2];
				dictionary2[key] = num + allLaunchableThing.stackCount;
			}
		}
	}

	public static void Close()
	{
		trader = null;
	}

	public static int LaunchableAmount(ThingDef resType)
	{
		if (!launchableAmounts.ContainsKey(resType))
		{
			Log.Error("Missing key " + resType);
			launchableAmounts.Add(resType, 0);
		}
		return launchableAmounts[resType];
	}

	public static int AmountDropping(ThingDef resType)
	{
		if (droppingAmounts.ContainsKey(resType))
		{
			return droppingAmounts[resType];
		}
		return 0;
	}

	public static int AmountPlayerTotal(ThingDef resDef)
	{
		return LaunchableAmount(resDef) + AmountDropping(resDef);
	}

	public static int AmountTraderTotal(ThingDef resDef)
	{
		return trader.commodities[resDef] - AmountDropping(resDef);
	}

	public static void SetToDrop(ThingDef resDef, int count)
	{
		if (!droppingAmounts.ContainsKey(resDef))
		{
			droppingAmounts.Add(resDef, 0);
		}
		Dictionary<ThingDef, int> dictionary;
		Dictionary<ThingDef, int> dictionary2 = (dictionary = droppingAmounts);
		ThingDef key;
		ThingDef key2 = (key = resDef);
		int num = dictionary[key];
		dictionary2[key2] = num + count;
	}

	public static void ResolveTrades()
	{
		foreach (KeyValuePair<ThingDef, int> droppingAmount in droppingAmounts)
		{
			ThingDef key = droppingAmount.Key;
			int value = droppingAmount.Value;
			if (value > 0)
			{
				Resolve_TransferToPlayer(key, value);
			}
			else if (value < 0)
			{
				GenResourceTransfer.SendResources(key, -1 * value, trader);
			}
		}
		things.ResolveTrades();
	}

	private static void Resolve_TransferToPlayer(ThingDef resDef, int amount)
	{
		int num = trader.commodities[resDef];
		if (amount > num)
		{
			Log.Error(string.Concat("Trying to take ", amount, " ", resDef, " from trader who has only ", num));
			amount = trader.commodities[resDef];
		}
		Dictionary<ThingDef, int> commodities;
		Dictionary<ThingDef, int> dictionary = (commodities = trader.commodities);
		ThingDef key;
		ThingDef key2 = (key = resDef);
		int num2 = commodities[key];
		dictionary[key2] = num2 - amount;
		while (amount > 0)
		{
			int num3 = Math.Min(amount, 75);
			Thing thing = ThingMaker.MakeThing(resDef);
			thing.stackCount = num3;
			amount -= num3;
			DropPodInfo dropPodInfo = new DropPodInfo();
			dropPodInfo.SingleContainedThing = thing;
			dropPodInfo.leaveSlag = false;
			DropPodUtility.MakeDropPodAt(RCellFinder.TradeDropSpot(), dropPodInfo);
		}
	}
}
