using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Dialog_Overview : Layer
{
	private const float TopAreaHeight = 60f;

	private const float TitleRectHeight = 40f;

	private const float SectionButtonSpacing = 6f;

	private List<OverviewTab> overviewTabs = new List<OverviewTab>();

	private OverviewTab curTab;

	private static readonly Vector2 WinSize = GenUI.MaxWinSize;

	public Dialog_Overview()
	{
		Vector2 winSize = WinSize;
		float x = winSize.x;
		Vector2 winSize2 = WinSize;
		SetCentered(x, winSize2.y);
		category = LayerCategory.GameDialog;
		doCloseX = true;
		clearNonEditDialogs = true;
		forcePause = true;
		closeOnEscapeKey = true;
		absorbAllInput = true;
		foreach (Type item2 in typeof(OverviewTab).AllLeafSubclasses())
		{
			OverviewTab item = (OverviewTab)Activator.CreateInstance(item2);
			overviewTabs.Add(item);
		}
		overviewTabs = overviewTabs.OrderByDescending((OverviewTab t) => t.order).ToList();
		curTab = overviewTabs[0];
	}

	protected override void DoWindowContents()
	{
		Rect innerRect = winRect.GetInnerRect(0f);
		GUI.BeginGroup(innerRect);
		FillWindow(innerRect.AtZero());
		GUI.EndGroup();
	}

	protected override void FillWindow(Rect inRect)
	{
		Text.Font = GameFont.Small;
		Rect rect = new Rect(0f, 0f, inRect.width, 40f);
		Text.Font = GameFont.Medium;
		Text.Alignment = TextAnchor.MiddleCenter;
		Widgets.Label(rect, "OverviewOf".Translate(Find.ColonyInfo.ColonyName));
		float num = 70f;
		Rect rect2 = new Rect(0f, num, inRect.width, inRect.height - num);
		Widgets.DrawMenuSection(rect2);
		curTab.PanelOnGUI(rect2);
		List<TabRecord> tabsEnum = overviewTabs.Select((OverviewTab panel) => new TabRecord(panel.title, delegate
		{
			curTab = panel;
		}, panel == curTab)).ToList();
		TabDrawer.DrawTabs(rect2, tabsEnum);
	}
}
