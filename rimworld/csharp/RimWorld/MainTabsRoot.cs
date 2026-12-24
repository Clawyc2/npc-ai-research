using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimWorld;

public class MainTabsRoot
{
	protected const int TabWidth = 200;

	public const int TabHeight = 35;

	public const int TabSpacing = 0;

	public TabInspect tabInspect = new TabInspect();

	public TabArchitect tabArchitect = new TabArchitect();

	public MainTab openTab;

	protected int tabButsDrawnThisFrame;

	protected MainTab lastFrameTabButtonMouseOver;

	public bool clickPassThrough;

	protected readonly Texture2D TabIcon_Inspect = ContentFinder<Texture2D>.Get("UI/Widgets/TabIcon_Inspect");

	protected readonly Texture2D TabIcon_Architect = ContentFinder<Texture2D>.Get("UI/Widgets/TabIcon_Architect");

	public MainTabsRoot()
	{
		openTab = tabInspect;
	}

	public void GameControlsOnGUI()
	{
		if (Event.current.type == EventType.Repaint)
		{
			openTab.PanelOnGUI();
			DoArchitectButton();
		}
		else
		{
			DoArchitectButton();
			openTab.PanelOnGUI();
		}
		bool flag = false;
		if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyBinds.architectMode)
		{
			flag = true;
		}
		if (Find.Selector.NumSelected == 0 && Event.current.type == EventType.MouseDown && Event.current.button == 1)
		{
			flag = true;
		}
		if (flag && openTab != tabArchitect)
		{
			tabInspect.selector.ClearSelection();
			ToggleTab(tabArchitect);
			Event.current.Use();
		}
		if (clickPassThrough)
		{
			openTab.PanelOnGUI();
			clickPassThrough = false;
		}
	}

	private void DoArchitectButton()
	{
		Text.Font = GameFont.Small;
		Rect rect = new Rect(0f, Screen.height - 35, 200f, 35f);
		if (WidgetsSpecial.IconButton(rect, "Architect".Translate(), TabIcon_Architect))
		{
			ToggleTab(tabArchitect);
		}
	}

	public void TabsUpdate()
	{
		openTab.PanelUpdate();
	}

	public void EscapeCurrentTab()
	{
		if (openTab != tabInspect)
		{
			ToggleTab(tabInspect);
		}
	}

	public void ToggleTab(MainTab ClickedTab)
	{
		if (openTab == ClickedTab)
		{
			if (openTab != tabInspect)
			{
				SoundDefOf.TabClose.PlayOneShotOnCamera();
				openTab.PanelClosing();
				openTab = tabInspect;
			}
		}
		else
		{
			openTab = ClickedTab;
			openTab.PanelOpened();
			SoundDefOf.TabOpen.PlayOneShotOnCamera();
		}
	}
}
