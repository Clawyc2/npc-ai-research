using System;
using Verse;
using Verse.Sound;

namespace RimWorld;

public abstract class Tradeable
{
	private const float BaseSellPriceReduction = 0.65f;

	public Thing thing;

	public TradeStatus status;

	protected static readonly SoundDef DefaultTakeSound = SoundDefOf.BuyThing;

	public bool Buyable => status == TradeStatus.InTrader || status == TradeStatus.ToLaunch;

	public bool Sellable => status == TradeStatus.OnPad || status == TradeStatus.ToDrop;

	public virtual float BasePrice => thing.def.basePrice * (float)thing.stackCount;

	public virtual string Label => thing.Label;

	public virtual string InfoStringShort => "Need info string short.";

	public SoundDef TakeSound => DefaultTakeSound;

	public virtual Layer NewInfoDialog
	{
		get
		{
			DialogChoiceConfig dialogChoiceConfig = new DialogChoiceConfig();
			dialogChoiceConfig.text = "No info.";
			return new Dialog_GeneralChoice(dialogChoiceConfig);
		}
	}

	public int BuyPrice
	{
		get
		{
			Pawn playerNegotiator = TradeSession.playerNegotiator;
			float num = 0f - SkillNeedDef.Named("TradePriceImprovement").FactorFor(playerNegotiator);
			float num2 = 1f + num;
			return (int)Math.Round(BasePrice * num2);
		}
	}

	public int SellPrice
	{
		get
		{
			Pawn playerNegotiator = TradeSession.playerNegotiator;
			float num = SkillNeedDef.Named("TradePriceImprovement").FactorFor(playerNegotiator);
			float num2 = 0.65f + num;
			int num3 = (int)Math.Round(BasePrice * num2);
			if (num3 >= BuyPrice)
			{
				Log.Message("Skill of negotitator trying to put sell price above buy price.");
				num3 = BuyPrice;
			}
			return num3;
		}
	}

	public Tradeable(Thing thing, TradeStatus status)
	{
		this.thing = thing;
		this.status = status;
	}

	public void TryBuy()
	{
		if (TradeSession.SilverFinalPlayer < BuyPrice)
		{
			Messages.Message("MessageColonyNotEnoughSilver".Translate(), MessageSound.Reject);
			return;
		}
		TakeSound.PlayOneShotOnCamera();
		if (status == TradeStatus.ToLaunch)
		{
			status = TradeStatus.OnPad;
		}
		if (status == TradeStatus.InTrader)
		{
			status = TradeStatus.ToDrop;
		}
		TradeSession.SetToDrop(ThingDefOf.Silver, -BuyPrice);
	}

	public void TrySell()
	{
		if (TradeSession.SilverFinalTrader < SellPrice)
		{
			Messages.Message("MessageTraderNotEnoughSilver".Translate(), MessageSound.Reject);
			return;
		}
		TakeSound.PlayOneShotOnCamera();
		if (status == TradeStatus.ToDrop)
		{
			status = TradeStatus.InTrader;
		}
		if (status == TradeStatus.OnPad)
		{
			status = TradeStatus.ToLaunch;
		}
		TradeSession.SetToDrop(ThingDefOf.Silver, SellPrice);
	}

	public void ResolveTrade()
	{
		if (status == TradeStatus.ToLaunch)
		{
			Launch();
		}
		if (status == TradeStatus.ToDrop)
		{
			Drop();
		}
	}

	protected virtual void Launch()
	{
		thing.DeSpawn();
		TradeSession.trader.things.Add(thing);
	}

	protected virtual void Drop()
	{
		TradeSession.trader.things.Remove(thing);
		IntVec3 loc = RCellFinder.TradeDropSpot();
		DropPodInfo dropPodInfo = new DropPodInfo();
		dropPodInfo.SingleContainedThing = thing;
		dropPodInfo.leaveSlag = false;
		DropPodUtility.MakeDropPodAt(loc, dropPodInfo);
	}

	public override string ToString()
	{
		return string.Concat(GetType(), "(", thing, ")");
	}
}
