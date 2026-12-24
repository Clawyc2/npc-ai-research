using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using Verse.Sound;
using VerseBase;

namespace RimWorld;

public class InspectPane
{
	private const float PaneWidth = 432f;

	private const float PaneInnerMargin = 12f;

	protected const float TabWidth = 72f;

	public const float TabHeight = 30f;

	private Type openTabType;

	private float recentHeight;

	public static readonly Vector2 PaneSize = new Vector2(432f, 195f);

	public static readonly Vector2 PaneInnerSize = new Vector2(PaneSize.x - 24f, PaneSize.y - 24f);

	private static readonly Texture2D TabButtonFillTex = MaterialMaker.NewSolidColorTexture(0.07450981f, 0.08627451f, 9f / 85f, 1f);

	private static IntVec3 lastSelectCell;

	private IEnumerable<object> Selected => Find.Selector.Selected;

	private Thing SelThing => Find.Selector.SingleSelectedThing;

	private Zone SelZone => Find.Selector.SelectedZone;

	private int NumSelected => Find.Selector.NumSelected;

	public float PaneTopY
	{
		get
		{
			float num = Screen.height;
			Vector2 paneSize = PaneSize;
			return num - paneSize.y;
		}
	}

	public float CurDrawHeight => recentHeight;

	private IEnumerable<ITab> CurTabs
	{
		get
		{
			if (NumSelected == 1)
			{
				if (SelThing != null && SelThing.def.inspectorTabsResolved != null)
				{
					return SelThing.def.inspectorTabsResolved;
				}
				if (SelZone != null)
				{
					return SelZone.GetInspectionTabs();
				}
			}
			return Enumerable.Empty<ITab>();
		}
	}

	public void InspectPaneUpdate()
	{
		foreach (ITab curTab in CurTabs)
		{
			if (curTab.IsVisible && curTab.GetType() == openTabType)
			{
				curTab.TabUpdate();
			}
		}
	}

	public void InspectPaneOnGUI()
	{
		Vector2 paneSize = PaneSize;
		recentHeight = paneSize.y;
		float paneTopY = PaneTopY;
		Vector2 paneSize2 = PaneSize;
		float x = paneSize2.x;
		Vector2 paneSize3 = PaneSize;
		Rect rect = new Rect(0f, paneTopY, x, paneSize3.y);
		if (NumSelected > 0)
		{
			Widgets.DrawWindow(rect);
			Rect innerRect = rect.GetInnerRect(12f);
			GUI.BeginGroup(innerRect);
			bool flag = true;
			if (NumSelected > 1)
			{
				flag = !Selected.Where((object t) => !InspectionUtility.CanInspectTogether(Selected.First(), t)).Any();
			}
			else if (Find.Selector.SelectedZone == null || Find.Selector.SelectedZone.ContainsSquare(lastSelectCell))
			{
				Rect rect2 = new Rect(innerRect.width - 30f, 0f, 30f, 30f);
				if (Widgets.ImageButton(rect2, ButtonTex.SelectOverlappingNext) || (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyBinds.selectNextInCell))
				{
					if (Find.Selector.SelectedZone == null)
					{
						lastSelectCell = Find.Selector.SingleSelectedThing.Position;
					}
					Find.Selector.SelectNextAt(lastSelectCell);
				}
				TooltipHandler.TipRegion(rect2, "SelectNextInSquareTip".Translate(KeyBinds.selectNextInCell.ToString()));
			}
			Rect rect3 = new Rect(0f, 0f, innerRect.width - 60f, 50f);
			string label = InspectionUtility.AdjustedLabelFor(Selected, rect3);
			rect3.width += 300f;
			Text.Font = GameFont.Medium;
			Widgets.Label(rect3, label);
			if (SelThing != null && flag && NumSelected == 1)
			{
				InspectionUtility.DrawHealthFor(SelThing);
				InspectionUtility.DrawInspectStringFor(SelThing);
				PawnKindDef pawnKindDef = null;
				if (SelThing is Pawn pawn)
				{
					pawnKindDef = pawn.kindDef;
				}
				Rect rect4 = new Rect(innerRect.width - 60f, 0f, 30f, 30f);
				Widgets.InfoButton(rect4.x, rect4.y, SelThing.def, pawnKindDef);
				TooltipHandler.TipRegion(rect4, "DefInfoTip".Translate());
			}
			GUI.EndGroup();
			InspectionUtility.DrawInspectCommandGridFor(Selected);
			DoTabs(CurTabs);
			GenUI.AbsorbClicksInRect(rect);
		}
		if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape && openTabType != null)
		{
			CloseOpenTab();
			Event.current.Use();
		}
	}

	private void DoTabs(IEnumerable<ITab> tabs)
	{
		float top = PaneTopY - 30f;
		float num = 360f;
		float width = 0f;
		bool flag = false;
		foreach (ITab tab in tabs)
		{
			if (tab.IsVisible)
			{
				Rect rect = new Rect(num, top, 72f, 30f);
				width = num;
				Text.Font = GameFont.Small;
				if (Widgets.TextButton(rect, tab.labelKey.Translate()))
				{
					ToggleTab(tab);
				}
				if (!tab.tutorHighlightTag.NullOrEmpty())
				{
					TutorUIHighlighter.HighlightOpportunity(tab.tutorHighlightTag, rect);
				}
				if (tab.GetType() == openTabType)
				{
					tab.DoTabGui();
					recentHeight = 700f;
					flag = true;
				}
				num -= 72f;
			}
		}
		if (flag)
		{
			GUI.DrawTexture(new Rect(0f, top, width, 30f), TabButtonFillTex);
		}
	}

	public void CloseOpenTab()
	{
		openTabType = null;
	}

	private void ToggleTab(ITab tab)
	{
		if ((tab == null && openTabType == null) || tab.GetType() == openTabType)
		{
			openTabType = null;
			SoundDefOf.TabClose.PlayOneShotOnCamera();
		}
		else
		{
			tab.Opening();
			openTabType = tab.GetType();
			SoundDefOf.TabOpen.PlayOneShotOnCamera();
		}
	}

	public void Reset()
	{
		openTabType = null;
	}
}
