using System.Collections.Generic;
using System.Linq;

namespace RimWorld;

public class TradePanel_People : TradePanel_Listing
{
	protected override bool WillTrade => TradeSession.trader.def.tradesSlaves;

	protected override string NoTradeString => TradeSession.trader.name + " does not deal in slaves.";

	protected override IEnumerable<Tradeable> Buyables => TradeSession.things.AllBuyables.Where((Tradeable tr) => tr is Tradeable_Pawn);

	protected override IEnumerable<Tradeable> Sellables => TradeSession.things.AllSellables.Where((Tradeable tr) => tr is Tradeable_Pawn);

	public TradePanel_People()
	{
		title = "People";
		buySectionTitle = "Purchasable slaves:";
		sellSectionTitle = "Sellable prisoners:";
	}
}
