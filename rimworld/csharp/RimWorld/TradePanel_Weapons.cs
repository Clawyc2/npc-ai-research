using System.Collections.Generic;
using System.Linq;

namespace RimWorld;

public class TradePanel_Weapons : TradePanel_Listing
{
	protected override bool WillTrade => TradeSession.trader.def.tradesWeapons;

	protected override string NoTradeString => TradeSession.trader.name + " does not deal in weapons.";

	protected override IEnumerable<Tradeable> Buyables => TradeSession.things.AllBuyables.Where((Tradeable tr) => tr is Tradeable_Equipment);

	protected override IEnumerable<Tradeable> Sellables => TradeSession.things.AllSellables.Where((Tradeable tr) => tr is Tradeable_Equipment);

	public TradePanel_Weapons()
	{
		title = "Weapons";
		buySectionTitle = "Purchasable weapons:";
		sellSectionTitle = "Sellable weapons:";
	}
}
