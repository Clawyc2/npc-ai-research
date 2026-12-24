using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimWorld;

public class TabArchitect : MainTab
{
	public const float WinWidth = 200f;

	private const float ButHeight = 32f;

	private List<UIPanel_Designation> desPanels = new List<UIPanel_Designation>();

	public UIPanel_Designation selectedDesPanel;

	public static float winHeight;

	public TabArchitect()
	{
		foreach (DesignationCategoryDef item in DefDatabase<DesignationCategoryDef>.AllDefs.OrderByDescending((DesignationCategoryDef dc) => dc.order))
		{
			desPanels.Add(new UIPanel_Designation(item));
		}
	}

	public override void PanelUpdate()
	{
		if (selectedDesPanel != null)
		{
			selectedDesPanel.PanelUpdate();
		}
	}

	public override void PanelOnGUI(Rect fillRect)
	{
		winHeight = (float)Mathf.CeilToInt((float)desPanels.Count / 2f) * 32f;
		Rect rect = new Rect(0f, (float)(Screen.height - 35) - winHeight, 200f, winHeight);
		Widgets.DrawWindow(rect);
		GUI.BeginGroup(rect);
		float num = rect.width / 2f;
		float num2 = 0f;
		float num3 = 0f;
		for (int i = 0; i < desPanels.Count; i++)
		{
			Rect butRect = new Rect(num2 * num, num3 * 32f, num, 32f);
			if (Widgets.TextButton(butRect, desPanels[i].def.label))
			{
				ClickedPanel(desPanels[i]);
			}
			num2 += 1f;
			if (num2 > 1f)
			{
				num2 = 0f;
				num3 += 1f;
			}
		}
		GUI.EndGroup();
		Rect innerRect = rect.GetInnerRect(-8f);
		GenUI.AbsorbClicksInRect(innerRect);
		if (selectedDesPanel != null)
		{
			selectedDesPanel.DesignationPanelOnGUI();
		}
		if (Event.current.type == EventType.MouseDown && Event.current.button == 0)
		{
			Find.UIMapRoot.mainTabsRoot.clickPassThrough = true;
			Find.UIMapRoot.mainTabsRoot.EscapeCurrentTab();
		}
		if ((Event.current.type == EventType.MouseDown && Event.current.button == 1) || (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape))
		{
			Find.UIMapRoot.mainTabsRoot.EscapeCurrentTab();
			Event.current.Use();
		}
	}

	protected void ClickedPanel(UIPanel_Designation Pan)
	{
		if (selectedDesPanel == Pan)
		{
			selectedDesPanel = null;
		}
		else
		{
			selectedDesPanel = Pan;
		}
		SoundDefOf.SubmenuSelect.PlayOneShotOnCamera();
	}
}
