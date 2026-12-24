using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.Sound;

namespace RimWorld;

public class CommodityDeal
{
	private Dictionary<ThingDef, int> playerBuying = new Dictionary<ThingDef, int>();

	public CommodityDeal()
	{
		Reset();
	}

	private void Reset()
	{
		playerBuying.Clear();
		foreach (ThingDef item in DefDatabase<ThingDef>.AllDefs.Where((ThingDef def) => def.CountAsResource))
		{
			playerBuying.Add(item, 0);
		}
	}

	public int AmountPlayerBuying(ThingDef rDef)
	{
		if (!playerBuying.ContainsKey(rDef))
		{
			Log.Error("Requested amount buying for non-trading ThingDef " + rDef);
			return 0;
		}
		return playerBuying[rDef];
	}

	protected int PostDealAmountOf(ThingDef rDef, Transactor trans)
	{
		return trans switch
		{
			Transactor.Player => TradeSession.AmountPlayerTotal(rDef) + AmountPlayerBuying(rDef), 
			Transactor.Trader => TradeSession.AmountTraderTotal(rDef) - AmountPlayerBuying(rDef), 
			_ => -1, 
		};
	}

	public AcceptanceReport TryIncrementAmount(ThingDef rDef)
	{
		if (PostDealAmountOf(rDef, Transactor.Trader) <= 0)
		{
			return new AcceptanceReport("Trader has no more.");
		}
		Dictionary<ThingDef, int> dictionary;
		Dictionary<ThingDef, int> dictionary2 = (dictionary = playerBuying);
		ThingDef key;
		ThingDef key2 = (key = rDef);
		int num = dictionary[key];
		dictionary2[key2] = num + 1;
		TransactionType trans = TransactionType.PlayerBuys;
		if (playerBuying[rDef] <= 0)
		{
			trans = TransactionType.TraderBuys;
		}
		Dictionary<ThingDef, int> dictionary3;
		Dictionary<ThingDef, int> dictionary4 = (dictionary3 = playerBuying);
		ThingDef key3 = (key = ThingDefOf.Silver);
		num = dictionary3[key];
		dictionary4[key3] = num - TradeSession.trader.PriceOf(rDef, trans);
		return AcceptanceReport.WasAccepted;
	}

	public AcceptanceReport TryDecrementAmount(ThingDef rDef)
	{
		if (PostDealAmountOf(rDef, Transactor.Player) <= 0)
		{
			return new AcceptanceReport("No more to sell.");
		}
		TransactionType trans = TransactionType.PlayerBuys;
		if (playerBuying[rDef] <= 0)
		{
			trans = TransactionType.TraderBuys;
		}
		Dictionary<ThingDef, int> dictionary;
		Dictionary<ThingDef, int> dictionary2 = (dictionary = playerBuying);
		ThingDef key;
		ThingDef key2 = (key = rDef);
		int num = dictionary[key];
		dictionary2[key2] = num - 1;
		Dictionary<ThingDef, int> dictionary3;
		Dictionary<ThingDef, int> dictionary4 = (dictionary3 = playerBuying);
		ThingDef key3 = (key = ThingDefOf.Silver);
		num = dictionary3[key];
		dictionary4[key3] = num + TradeSession.trader.PriceOf(rDef, trans);
		return AcceptanceReport.WasAccepted;
	}

	public void TryExecuteDeal()
	{
		if (PostDealAmountOf(ThingDefOf.Silver, Transactor.Trader) < 0)
		{
			Find.UIRoot.layers.FirstLayerOfType<Dialog_Trade>().panelCommodities.FlashSilver();
			Messages.Message("MessageTraderCannotAfford".Translate(), MessageSound.Reject);
			return;
		}
		if (PostDealAmountOf(ThingDefOf.Silver, Transactor.Player) < 0)
		{
			Find.UIRoot.layers.FirstLayerOfType<Dialog_Trade>().panelCommodities.FlashSilver();
			Messages.Message("MessageColonyCannotAfford".Translate(), MessageSound.Reject);
			return;
		}
		IEnumerable<ThingDef> enumerable = from kvp in playerBuying
			where kvp.Value != 0
			select kvp.Key;
		if (!enumerable.Any())
		{
			return;
		}
		SoundDefOf.BuyThing.PlayOneShotOnCamera();
		foreach (ThingDef item in enumerable)
		{
			TradeSession.SetToDrop(item, AmountPlayerBuying(item));
		}
		Reset();
	}
}
