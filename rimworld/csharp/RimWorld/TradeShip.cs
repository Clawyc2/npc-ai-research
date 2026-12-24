using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class TradeShip : PassingShip
{
	public TraderKindDef def;

	public List<Thing> things = new List<Thing>();

	public Dictionary<ThingDef, int> commodities = new Dictionary<ThingDef, int>();

	public override string FullTitle => "Trading ship: " + name + " (" + def.label + ")";

	public int Silver
	{
		get
		{
			if (commodities.ContainsKey(ThingDefOf.Silver))
			{
				return commodities[ThingDefOf.Silver];
			}
			return 0;
		}
		set
		{
			if (commodities.ContainsKey(ThingDefOf.Silver))
			{
				commodities[ThingDefOf.Silver] = value;
			}
			else
			{
				commodities.Add(ThingDefOf.Silver, value);
			}
		}
	}

	public IEnumerable<ThingDef> TradingCommodityDefs => def.commodityDefs.Select((StockDef r) => r.itemDef);

	public TradeShip()
	{
	}

	public TradeShip(TraderKindDef def)
	{
		this.def = def;
		name = DefDatabase<NameMakerDef>.GetNamed("NamerTraderGeneral").GetRandomName(Find.VisitorManager.passingShips.Select((PassingShip vis) => vis.name));
		things = def.NewStockThings();
		commodities = def.NewStockCommodities();
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Defs.LookDef(ref def, "def");
		Scribe_Collections.LookList(ref things, "things", LookMode.Deep);
		Scribe_Collections.LookDictionary(ref commodities, "commodities", LookMode.DefReference, LookMode.Value);
	}

	public override void TryOpenComms(Pawn negotiator)
	{
		if (!base.Departed)
		{
			TradeSession.SetupFor(this);
			TradeSession.playerNegotiator = negotiator;
			Find.UIMapRoot.layers.Add(new Dialog_Trade(this));
		}
	}

	public void CommsClosing()
	{
		TradeSession.ResolveTrades();
	}

	public int PriceOf(ThingDef resDef, TransactionType trans)
	{
		PriceType priceType = PriceTypeOf(resDef, trans);
		float num = 1f;
		if (priceType == PriceType.VeryCheap)
		{
			num = 0.5f;
		}
		if (priceType == PriceType.Cheap)
		{
			num = 0.75f;
		}
		if (priceType == PriceType.Normal)
		{
			num = 1f;
		}
		if (priceType == PriceType.Expensive)
		{
			num = 2f;
		}
		if (priceType == PriceType.Exorbitant)
		{
			num = 4f;
		}
		float num2 = 1f;
		if (TradeSession.playerNegotiator != null)
		{
			num2 = Mathf.Clamp(TradeSession.playerNegotiator.healthTracker.GetEfficiency(PawnActivity.Talking), 0f, 1f);
		}
		float num3 = 1f;
		num3 = ((trans != TransactionType.PlayerBuys) ? (num3 - 0.5f * (1f - num2)) : (num3 + (1f - num2)));
		float f = resDef.basePrice * num * num3;
		if (trans == TransactionType.PlayerBuys)
		{
			return Mathf.Max(Mathf.CeilToInt(f), 1);
		}
		return Mathf.FloorToInt(f);
	}

	public PriceType PriceTypeOf(ThingDef resDef, TransactionType trans)
	{
		if (resDef == ThingDefOf.Silver)
		{
			return PriceType.Undefined;
		}
		StockDef stockDef = def.commodityDefs.Where((StockDef r) => r.itemDef == resDef).FirstOrDefault();
		if (stockDef == null)
		{
			Log.Error(string.Concat("Missing resource data for ", resDef, ", transaction=", trans));
			return PriceType.Undefined;
		}
		if (trans == TransactionType.PlayerBuys)
		{
			return stockDef.dropPriceModifier;
		}
		return stockDef.launchPriceModifier;
	}

	public bool WillTrade(ThingDef resDef)
	{
		return def.commodityDefs.Where((StockDef r) => r.itemDef == resDef).Any();
	}

	protected override void Depart()
	{
		base.Depart();
	}

	public override string ToString()
	{
		return FullTitle;
	}
}
