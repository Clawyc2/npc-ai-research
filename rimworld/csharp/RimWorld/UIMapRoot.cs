using UnityEngine;
using Verse;

namespace RimWorld;

public class UIMapRoot : UIRoot
{
	public ThingOverlays thingOverlays = new ThingOverlays();

	public MainTabsRoot mainTabsRoot = new MainTabsRoot();

	private MouseoverReadout mouseoverReadout = new MouseoverReadout();

	public GlobalControls globalControls = new GlobalControls();

	protected ResourceReadout resourceReadout = new ResourceReadout();

	public AlertsReadout alerts = new AlertsReadout();

	public override void UIRootOnGUI()
	{
		Find.TooltipGiverList.DispenseAllThingTooltips();
		if (Event.current.type != EventType.Repaint && Event.current.type != EventType.Layout)
		{
			DebugTools.DebugToolsOnGUI();
			base.UIRootOnGUI();
			if (!screenshotMode.FiltersCurrentEvent)
			{
				Find.SquadBrianManager.SquadBrainManagerOnGUI();
				alerts.AlertsReadoutOnGUI();
				Find.TutorNoteManager.DrawTutorElementsOnMap();
				Find.TutorNoteManager.DrawTutorElementsOverGUI();
				globalControls.GlobalControlsOnGUI();
				mainTabsRoot.GameControlsOnGUI();
				resourceReadout.ResourceReadoutOnGUI();
				mouseoverReadout.MouseoverReadoutOnGUI();
			}
			thingOverlays.ThingOverlaysOnGUI();
		}
		else
		{
			thingOverlays.ThingOverlaysOnGUI();
			if (!screenshotMode.FiltersCurrentEvent)
			{
				mouseoverReadout.MouseoverReadoutOnGUI();
				Find.TutorNoteManager.DrawTutorElementsOnMap();
				resourceReadout.ResourceReadoutOnGUI();
				mainTabsRoot.GameControlsOnGUI();
				globalControls.GlobalControlsOnGUI();
				alerts.AlertsReadoutOnGUI();
				Find.TutorNoteManager.DrawTutorElementsOverGUI();
				Find.SquadBrianManager.SquadBrainManagerOnGUI();
			}
			base.UIRootOnGUI();
			DebugTools.DebugToolsOnGUI();
		}
		if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape)
		{
			Event.current.Use();
			Find.UIMapRoot.layers.Add(new Page_MainMenu());
		}
		Find.DebugDrawer.DebugDrawerOnGUI();
	}

	public override void UIRootUpdate()
	{
		base.UIRootUpdate();
		Messages.Update();
		mainTabsRoot.TabsUpdate();
		SelectionDrawer.DrawSelectionOverlays();
		alerts.AlertsReadoutUpdate();
	}
}
