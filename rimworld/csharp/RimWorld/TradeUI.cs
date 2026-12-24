using System;
using UnityEngine;
using Verse;

namespace RimWorld;

public static class TradeUI
{
	public const float IntervalYMain = 28f;

	public const float IntervalYTrading = 45f;

	public const float ResourceIconSize = 27f;

	private static float curY;

	private static TradeShip trader;

	public static readonly Color NoTradeColor = new Color(0.5f, 0.5f, 0.5f);

	private static readonly Texture2D EmptyArrowRight = ContentFinder<Texture2D>.Get("UI/Widgets/EmptyArrowRight");

	private static readonly Vector2 DragSliderSize = new Vector2(90f, 25f);

	public static void DrawResource(ThingDef rDef, float lineY)
	{
		curY = lineY;
		DrawIcon(rDef, 0f);
		DrawAmountHeld(rDef, 34f, 100f, TextAnchor.MiddleLeft, TransactionType.None);
	}

	private static void DrawAmountHeld(ThingDef rDef, float leftX, float width, TextAnchor alignment, TransactionType transType)
	{
		Rect rect = new Rect(leftX, curY, width, 27f);
		int num = transType switch
		{
			TransactionType.None => Find.ResourceCounter.CountedAmount(rDef), 
			TransactionType.PlayerBuys => TradeSession.AmountPlayerTotal(rDef), 
			TransactionType.TraderBuys => TradeSession.AmountTraderTotal(rDef), 
			_ => throw new ArgumentException(), 
		};
		Text.Alignment = alignment;
		Widgets.Label(rect, GenString.NumberString(num));
		Text.Alignment = TextAnchor.UpperLeft;
	}

	public static void DrawResourceForTrade(ThingDef rDef, float lineY)
	{
		DrawResourceForTrade(rDef, lineY, drawSlider: true);
	}

	public static void DrawResourceForTrade(ThingDef rDef, float lineY, bool drawSlider)
	{
		curY = lineY;
		trader = TradeSession.trader;
		DrawIcon(rDef, 30f);
		DrawAmountHeld(rDef, 64f, 80f, TextAnchor.MiddleLeft, TransactionType.PlayerBuys);
		DrawPriceType(rDef, 110f, 100f, TextAnchor.MiddleRight, TransactionType.PlayerBuys);
		DrawPrice(rDef, 220f, 100f, TextAnchor.MiddleLeft, TransactionType.PlayerBuys);
		if (drawSlider)
		{
			DrawDragSlider(rDef, 375f);
		}
		DrawPrice(rDef, 405f, 100f, TextAnchor.MiddleRight, TransactionType.TraderBuys);
		DrawPriceType(rDef, 515f, 100f, TextAnchor.MiddleLeft, TransactionType.TraderBuys);
		DrawAmountHeld(rDef, 605f, 80f, TextAnchor.MiddleRight, TransactionType.TraderBuys);
		DrawIcon(rDef, 695f);
	}

	private static void DrawIcon(ThingDef rDef, float leftX)
	{
		Rect rect = new Rect(leftX, curY, 27f, 27f);
		GUI.DrawTexture(rect, rDef.uiIcon);
		TooltipHandler.TipRegion(rect, new TipSignal(() => rDef.label + ": " + rDef.description, 9241));
	}

	private static void DrawPrice(ThingDef rDef, float x, float width, TextAnchor alignment, TransactionType trans)
	{
		if (rDef != ThingDefOf.Silver)
		{
			Rect rect = new Rect(x, curY, width, 28f);
			Text.Alignment = alignment;
			Widgets.Label(rect, "$" + trader.PriceOf(rDef, trans));
		}
	}

	private static void DrawPriceType(ThingDef rDef, float x, float width, TextAnchor alignment, TransactionType trans)
	{
		if (rDef == ThingDefOf.Silver)
		{
			return;
		}
		PriceType priceType = trader.PriceTypeOf(rDef, trans);
		if (priceType != 0)
		{
			string label = "ERROR in DrawPriceType";
			if (priceType == PriceType.VeryCheap)
			{
				GUI.color = new Color(0f, 1f, 0f);
				label = "Very cheap";
			}
			if (priceType == PriceType.Cheap)
			{
				GUI.color = new Color(0.5f, 1f, 0.5f);
				label = "Cheap";
			}
			if (priceType == PriceType.Normal)
			{
				label = string.Empty;
			}
			if (priceType == PriceType.Expensive)
			{
				GUI.color = new Color(1f, 0.5f, 0.5f);
				label = "Expensive";
			}
			if (priceType == PriceType.Exorbitant)
			{
				GUI.color = new Color(1f, 0f, 0f);
				label = "Exorbitant";
			}
			Rect rect = new Rect(x, curY, width, 28f);
			Text.Alignment = alignment;
			Widgets.Label(rect, label);
			GUI.color = Color.white;
		}
	}

	private static void DrawDragSlider(ThingDef rDef, float centerX)
	{
		Vector2 dragSliderSize = DragSliderSize;
		float left = centerX - dragSliderSize.x / 2f;
		float top = curY + 4f;
		Vector2 dragSliderSize2 = DragSliderSize;
		float x = dragSliderSize2.x;
		Vector2 dragSliderSize3 = DragSliderSize;
		Rect rect = new Rect(left, top, x, dragSliderSize3.y);
		float height = rect.height;
		bool flag = TradeSession.curDeal.AmountPlayerBuying(rDef) > 0;
		bool flag2 = TradeSession.curDeal.AmountPlayerBuying(rDef) < 0;
		Rect slRect = new Rect(rect);
		slRect.x -= height;
		slRect.width += height * 2f;
		if (rDef != ThingDefOf.Silver && DragSliderManager.DragSlider(slRect, TradeSliders.TradeSliderDraggingUpdate, TradeSliders.TradeSliderDraggingCompleted))
		{
			TradeSliders.dragDef = rDef;
			TradeSliders.dragBaseAmount = TradeSession.curDeal.AmountPlayerBuying(rDef);
			TradeSliders.dragLimitWarningGiven = false;
		}
		int num = TradeSession.curDeal.AmountPlayerBuying(rDef);
		string empty = string.Empty;
		if (num > 0)
		{
			empty = num.ToString();
		}
		else if (num < 0)
		{
			empty = (-num).ToString();
		}
		else
		{
			GUI.color = NoTradeColor;
			empty = "0";
		}
		if (slRect.Contains(Event.current.mousePosition))
		{
			GUI.color = Color.yellow;
		}
		Text.Alignment = TextAnchor.MiddleCenter;
		rect.y += 2f;
		Widgets.Label(rect, empty);
		rect.y -= 2f;
		Text.Alignment = TextAnchor.UpperLeft;
		GUI.color = Color.white;
		if (flag || flag2)
		{
			Rect position = new Rect(rect.x + rect.width / 2f - (float)(EmptyArrowRight.width / 2), rect.y + rect.height / 2f - (float)(EmptyArrowRight.height / 2), EmptyArrowRight.width, EmptyArrowRight.height);
			if (flag)
			{
				position.x += position.width;
				position.width *= -1f;
			}
			GUI.DrawTexture(position, EmptyArrowRight);
		}
	}
}
