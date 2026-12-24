using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class TraderKindDef : Def
{
	public bool tradesSlaves;

	public bool tradesWeapons;

	public bool sellsSlaves;

	public bool sellsWeapons;

	public List<StockDef> commodityDefs = new List<StockDef>();

	public override void PostLoad()
	{
		base.PostLoad();
		foreach (StockDef commodityDef in commodityDefs)
		{
			commodityDef.PostLoad();
		}
	}

	public override void ResolveReferences()
	{
		base.ResolveReferences();
		foreach (StockDef commodityDef in commodityDefs)
		{
			commodityDef.ResolveReferences();
		}
	}

	public List<Thing> NewStockThings()
	{
		if (sellsSlaves)
		{
			return GenTrade.RandomTradeableList_Slaves();
		}
		if (sellsWeapons)
		{
			return GenTrade.RandomTradeableList_Guns();
		}
		return new List<Thing>();
	}

	public Dictionary<ThingDef, int> NewStockCommodities()
	{
		Dictionary<ThingDef, int> dictionary = new Dictionary<ThingDef, int>();
		foreach (StockDef commodityDef in commodityDefs)
		{
			int value = commodityDef.RandomAmount();
			dictionary.Add(commodityDef.itemDef, value);
		}
		return dictionary;
	}
}
