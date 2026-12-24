using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld;

public abstract class TradePanel_Listing : TradePanel
{
	private const float SilverAreaHeight = 70f;

	private const float SilverDrawHeight = 35f;

	private const int SectTitleHeight = 30;

	private const float ItemBuyInterfaceHeight = 76f;

	private const float BuyButtonWidth = 90f;

	private const float InfoButLeftX = 130f;

	protected string buySectionTitle = "Buyables:";

	protected string sellSectionTitle = "Sellables:";

	private Vector2 scrollPos = Vector2.zero;

	private static readonly Vector2 TransactorLabelPos = new Vector2(34f, 0f);

	private static readonly Texture2D PawnBuyInterfaceBGTex = MaterialMaker.NewSolidColorTexture(new Color(0f, 0f, 0f, 0.2f));

	protected abstract bool WillTrade { get; }

	protected abstract string NoTradeString { get; }

	protected abstract IEnumerable<Tradeable> Buyables { get; }

	protected abstract IEnumerable<Tradeable> Sellables { get; }

	public override void TradePanelOnGUI(Vector2 fillSize)
	{
		if (!WillTrade)
		{
			Rect rect = new Rect(0f, 0f, fillSize.x, 100f);
			Text.Alignment = TextAnchor.MiddleCenter;
			Widgets.Label(rect, NoTradeString);
			Text.Alignment = TextAnchor.UpperLeft;
			return;
		}
		Vector2 transactorLabelPos = TransactorLabelPos;
		Rect rect2 = new Rect(0f, transactorLabelPos.y, 100f, 70f);
		Vector2 transactorLabelPos2 = TransactorLabelPos;
		rect2.x = transactorLabelPos2.x;
		Widgets.Label(rect2, "Colony");
		float num = fillSize.x - rect2.width;
		Vector2 transactorLabelPos3 = TransactorLabelPos;
		rect2.x = num - transactorLabelPos3.x;
		Text.Alignment = TextAnchor.UpperRight;
		Widgets.Label(rect2, "Trader");
		Text.Alignment = TextAnchor.UpperLeft;
		Rect position = new Rect(0f, 35f, fillSize.x, 999f);
		GUI.BeginGroup(position);
		TradeUI.DrawResourceForTrade(ThingDefOf.Silver, 0f, drawSlider: false);
		GUI.EndGroup();
		List<Tradeable> list = Buyables.ToList();
		List<Tradeable> list2 = Sellables.ToList();
		float height = 60f + (float)(list.Count + list2.Count) * 86f;
		Rect viewRect = new Rect(0f, 0f, fillSize.x - 16f, height);
		Rect outRect = new Rect(0f, 70f, fillSize.x, fillSize.y - 70f);
		scrollPos = Widgets.BeginScrollView(outRect, scrollPos, viewRect);
		float num2 = 0f;
		Rect rect3 = new Rect(0f, 0f, viewRect.width, 30f);
		Rect buyRect = new Rect(0f, rect3.height, viewRect.width, 76f);
		if (list.Count > 0)
		{
			Text.Alignment = TextAnchor.MiddleCenter;
			rect3.y = num2;
			Widgets.Label(rect3, buySectionTitle);
			num2 += rect3.height;
			foreach (Tradeable item in list)
			{
				buyRect.y = num2;
				DrawTradeInterfaceFor(item, buyRect, BuySellMode.Buying);
				num2 += 86f;
			}
		}
		if (list2.Count > 0)
		{
			Text.Alignment = TextAnchor.MiddleCenter;
			rect3.y = num2;
			Widgets.Label(rect3, sellSectionTitle);
			num2 += rect3.height;
			foreach (Tradeable item2 in list2)
			{
				buyRect.y = num2;
				DrawTradeInterfaceFor(item2, buyRect, BuySellMode.Selling);
				num2 += 86f;
			}
		}
		Widgets.EndScrollView();
	}

	private static void DrawTradeInterfaceFor(Tradeable trad, Rect buyRect, BuySellMode tradeMode)
	{
		GUI.DrawTexture(buyRect, PawnBuyInterfaceBGTex);
		Rect innerRect = buyRect.GetInnerRect(10f);
		GUI.BeginGroup(innerRect);
		Text.Font = GameFont.Small;
		Text.Alignment = TextAnchor.UpperLeft;
		Widgets.Label(new Rect(0f, 0f, 250f, 30f), trad.Label);
		Widgets.Label(label: "$" + ((tradeMode != 0) ? trad.SellPrice : trad.BuyPrice), rect: new Rect(0f, 30f, 150f, 30f));
		Rect rect = new Rect(130f, 0f, innerRect.width - 10f - 130f - 10f - 90f - 10f - 90f - 10f, innerRect.height);
		Text.Font = GameFont.Tiny;
		Widgets.Label(rect, trad.InfoStringShort);
		Text.Font = GameFont.Small;
		Rect butRect = new Rect(innerRect.width - 180f - 10f, 0f, 90f, innerRect.height);
		if (Widgets.TextButton(butRect, "Info"))
		{
			Find.LayerStack.Add(trad.NewInfoDialog);
		}
		Rect butRect2 = new Rect(innerRect.width - 90f, 0f, 90f, innerRect.height);
		if (tradeMode == BuySellMode.Buying && Widgets.TextButton(butRect2, "Buy"))
		{
			trad.TryBuy();
		}
		if (tradeMode == BuySellMode.Selling && Widgets.TextButton(butRect2, "Sell"))
		{
			trad.TrySell();
		}
		GUI.EndGroup();
	}
}
