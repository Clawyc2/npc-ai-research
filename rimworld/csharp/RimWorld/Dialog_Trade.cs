using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimWorld;

public class Dialog_Trade : Layer
{
	private const float Pad = 12f;

	private const float TopAreaHeight = 100f;

	private const float TitleAreaHeight = 45f;

	private const float TabWidth = 100f;

	private const float TabAreaHeight = 40f;

	private const float TabSpacing = 10f;

	private TradePanel currentPanel;

	public TradePanel_Commodities panelCommodities = new TradePanel_Commodities();

	public TradePanel_People panelPeople = new TradePanel_People();

	public TradePanel_Weapons panelWeapons = new TradePanel_Weapons();

	private static readonly Vector2 SilverLabelLoc = new Vector2(30f, 39f);

	private IEnumerable<TradePanel> AllTabs
	{
		get
		{
			yield return panelCommodities;
			yield return panelPeople;
			yield return panelWeapons;
		}
	}

	public Dialog_Trade(TradeShip targetTrader)
	{
		currentPanel = panelCommodities;
		Find.ConceptTracker.TeachOpportunity(ConceptDefOf.BuildOrbitalTradeBeacon, OpportunityType.Critical);
		SetCentered(800f, 800f);
		category = LayerCategory.GameUI;
		absorbAllInput = true;
		closeOnEscapeKey = true;
		doCloseButton = true;
		doCloseX = true;
		clearNonEditDialogs = true;
		forcePause = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		ConceptDef conceptDef = ConceptDef.Named("TradeGoodsMustBeNearBeacon");
		if (!KnowledgeDatabase.IsLockedComplete(conceptDef))
		{
			string msg = conceptDef.helpTextKeys[0].Translate();
			Find.LayerStack.Add(Dialog_NodeTree.SimpleNotifyDialog(msg));
			KnowledgeDatabase.KnowledgeDemonstrated(conceptDef, KnowledgeAmount.Total);
		}
		Rect position = new Rect(0f, 0f, inRect.width, 100f);
		GUI.BeginGroup(position);
		Rect rect = new Rect(0f, 0f, position.width, 45f);
		Text.Font = GameFont.Medium;
		Text.Alignment = TextAnchor.MiddleCenter;
		Widgets.Label(rect, TradeSession.trader.FullTitle);
		Vector2 silverLabelLoc = SilverLabelLoc;
		float x = silverLabelLoc.x;
		Vector2 silverLabelLoc2 = SilverLabelLoc;
		Rect rect2 = new Rect(x, silverLabelLoc2.y, 200f, 30f);
		if (rect2.Contains(Event.current.mousePosition))
		{
			GUI.DrawTexture(rect2, GenUI.HighlightTex);
		}
		Text.Font = GameFont.Small;
		Text.Alignment = TextAnchor.MiddleLeft;
		Widgets.Label(rect2, "YourTradeableSilver".Translate(TradeSession.SilverFinalPlayer));
		Text.Alignment = TextAnchor.UpperLeft;
		TooltipHandler.TipRegion(rect2, "YourTradeableSilverTip".Translate());
		GUI.EndGroup();
		Rect rect3 = new Rect(0f, 100f, inRect.width, inRect.height - 100f - 60f);
		Widgets.DrawMenuSection(rect3);
		TabDrawer.DrawTabs(rect3, AllTabs.Select((TradePanel tab) => new TabRecord(tab.title, delegate
		{
			SelectPanel(tab);
		}, currentPanel == tab)));
		Rect innerRect = rect3.GetInnerRect(12f);
		GUI.BeginGroup(innerRect);
		Vector2 fillSize = new Vector2(innerRect.width, innerRect.height);
		currentPanel.TradePanelOnGUI(fillSize);
		GUI.EndGroup();
	}

	protected override void OnPreClose()
	{
		base.OnPreClose();
		TradeSession.trader.CommsClosing();
	}

	private void SelectPanel(TradePanel newPanel)
	{
		if (currentPanel != newPanel)
		{
			currentPanel = newPanel;
			SoundDefOf.PageChange.PlayOneShotOnCamera();
		}
	}
}
