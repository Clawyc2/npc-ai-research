using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld;

public class TradePanel_Commodities : TradePanel
{
	private const float TopAreaHeight = 70f;

	private const float BottomAreaHeight = 150f;

	private const float ColumnWidth = 120f;

	private const float FirstCommodityY = 16f;

	private float lastSilverFlashTime = -100f;

	private Vector2 commoditiesScrollPosition = Vector2.zero;

	private static readonly Vector2 BottomButtonsSize = new Vector2(100f, 35f);

	private static readonly Vector2 TransactorLabelPos = new Vector2(34f, 10f);

	private static readonly Texture2D CommodityColumnBGTex = GenUI.HighlightTex;

	private static readonly Texture2D FlashTex = MaterialMaker.NewSolidColorTexture(new Color(1f, 0f, 0f, 0.4f));

	public TradePanel_Commodities()
	{
		title = "Commodities";
	}

	public void FlashSilver()
	{
		lastSilverFlashTime = Time.time;
	}

	public override void TradePanelOnGUI(Vector2 fillSize)
	{
		Rect position = new Rect(0f, 0f, 120f, fillSize.y - 150f);
		GUI.DrawTexture(position, CommodityColumnBGTex);
		Rect position2 = new Rect(fillSize.x - 120f, 0f, 120f, fillSize.y - 150f);
		GUI.DrawTexture(position2, CommodityColumnBGTex);
		Vector2 transactorLabelPos = TransactorLabelPos;
		Rect rect = new Rect(0f, transactorLabelPos.y, 100f, 70f);
		Vector2 transactorLabelPos2 = TransactorLabelPos;
		rect.x = transactorLabelPos2.x;
		Widgets.Label(rect, "Colony");
		float num = fillSize.x - rect.width;
		Vector2 transactorLabelPos3 = TransactorLabelPos;
		rect.x = num - transactorLabelPos3.x;
		Text.Alignment = TextAnchor.UpperRight;
		Widgets.Label(rect, "Trader");
		Text.Alignment = TextAnchor.UpperLeft;
		Vector2 transactorLabelPos4 = TransactorLabelPos;
		Rect rect2 = new Rect(180f, transactorLabelPos4.y, 200f, 200f);
		Widgets.Label(rect2, "Buy at");
		rect2.x = 335f;
		Text.Alignment = TextAnchor.UpperRight;
		Widgets.Label(rect2, "Sell at");
		Text.Alignment = TextAnchor.UpperLeft;
		GUI.color = new Color(1f, 1f, 1f, 0.6f);
		Text.Font = GameFont.Tiny;
		Rect rect3 = new Rect(fillSize.x / 2f - 100f, 55f, 200f, 50f);
		Text.Alignment = TextAnchor.UpperCenter;
		Widgets.Label(rect3, "Drag to trade");
		Text.Alignment = TextAnchor.UpperLeft;
		GUI.color = Color.white;
		Text.Font = GameFont.Small;
		List<ThingDef> list = TradeSession.trader.TradingCommodityDefs.ToList();
		float height = 16f + (float)list.Count * 45f;
		commoditiesScrollPosition = Widgets.BeginScrollView(new Rect(0f, 70f, fillSize.x, fillSize.y - 70f - 150f), viewRect: new Rect(0f, 0f, fillSize.x - 16f, height), scrollPosition: commoditiesScrollPosition);
		float num2 = 16f;
		foreach (ThingDef item in list)
		{
			if (item != ThingDefOf.Silver)
			{
				TradeUI.DrawResourceForTrade(item, num2);
				num2 += 45f;
			}
		}
		Widgets.EndScrollView();
		float top = fillSize.y - 150f + 10f;
		Rect position3 = new Rect(0f, top, fillSize.x, 50f);
		GUI.BeginGroup(position3);
		TradeUI.DrawResourceForTrade(ThingDefOf.Silver, 0f);
		GUI.EndGroup();
		Rect position4 = new Rect(fillSize.x / 2f - 100f, top, 200f, 30f);
		if (Time.time - lastSilverFlashTime < 0.5f)
		{
			GUI.DrawTexture(position4, FlashTex);
		}
		float num3 = fillSize.x / 2f;
		Vector2 bottomButtonsSize = BottomButtonsSize;
		float left = num3 - bottomButtonsSize.x - 5f;
		float y = fillSize.y;
		Vector2 bottomButtonsSize2 = BottomButtonsSize;
		float top2 = y - bottomButtonsSize2.y - 10f;
		Vector2 bottomButtonsSize3 = BottomButtonsSize;
		float x = bottomButtonsSize3.x;
		Vector2 bottomButtonsSize4 = BottomButtonsSize;
		Rect butRect = new Rect(left, top2, x, bottomButtonsSize4.y);
		if (Widgets.TextButton(butRect, "Trade"))
		{
			TradeSession.curDeal.TryExecuteDeal();
		}
		butRect.x += butRect.width + 10f;
		if (Widgets.TextButton(butRect, "Reset"))
		{
			TradeSession.curDeal = new CommodityDeal();
		}
	}
}
