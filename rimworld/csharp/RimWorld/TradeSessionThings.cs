using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public class TradeSessionThings
{
	private List<Tradeable> tradeables = new List<Tradeable>();

	public IEnumerable<Tradeable> AllTradeables => tradeables;

	public IEnumerable<Tradeable> AllBuyables => tradeables.Where((Tradeable tr) => tr.Buyable);

	public IEnumerable<Tradeable> AllSellables => tradeables.Where((Tradeable tr) => tr.Sellable);

	public IEnumerable<Thing> ThingsOnPad => from rec in tradeables
		where rec.status == TradeStatus.OnPad
		select rec.thing;

	public TradeSessionThings(TradeShip trader)
	{
		foreach (Thing allLaunchableThing in TradeUtility.AllLaunchableThings)
		{
			if (allLaunchableThing is Equipment equipment)
			{
				tradeables.Add(new Tradeable_Equipment(equipment, TradeStatus.OnPad));
			}
		}
		foreach (Pawn item in Find.ListerPawns.PrisonersOfColony)
		{
			if (item.prisoner.Secure && item.SpawnedInWorld)
			{
				tradeables.Add(new Tradeable_Pawn(item, TradeStatus.OnPad));
			}
		}
		foreach (Thing thing in trader.things)
		{
			if (thing is Pawn pawn)
			{
				tradeables.Add(new Tradeable_Pawn(pawn, TradeStatus.InTrader));
			}
			else if (thing is Equipment equipment2)
			{
				tradeables.Add(new Tradeable_Equipment(equipment2, TradeStatus.InTrader));
			}
			else
			{
				Log.Error("Don't know how to handle trader thing " + thing);
			}
		}
	}

	public void ResolveTrades()
	{
		foreach (Tradeable tradeable in tradeables)
		{
			tradeable.ResolveTrade();
		}
	}
}
