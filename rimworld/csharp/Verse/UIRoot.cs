using RimWorld;
using UnityEngine;
using Verse.Noise;

namespace Verse;

public abstract class UIRoot
{
	protected DevToolStarter devToolStarter = new DevToolStarter();

	public LayerStack layers = new LayerStack();

	protected ScreenshotModeHandler screenshotMode = new ScreenshotModeHandler();

	private ShortcutKeys shortcutKeys = new ShortcutKeys();

	public FeedbackFloaters feedbackFloaters = new FeedbackFloaters();

	public virtual void UIRootOnGUI()
	{
		GUIEventFilterForOSX.CheckRejectGUIEvent();
		DebugInputLogger.InputLogOnGUI();
		screenshotMode.ScreenshotModesOnGUI();
		shortcutKeys.ShortcutKeysOnGUI();
		if (Event.current.type != EventType.Repaint && Event.current.type != EventType.Layout)
		{
			LogPane.LogPaneOnGui();
			if (!screenshotMode.FiltersCurrentEvent)
			{
				TooltipHandler.DoTooltipGUI();
				feedbackFloaters.FeedbackOnGUI();
				DragSliderManager.DragSlidersOnGUI();
				Messages.MessagesDoGUI();
			}
			layers.LayerStackOnGui();
			if (!screenshotMode.FiltersCurrentEvent)
			{
				devToolStarter.DevToolStarterOnGUI();
			}
		}
		else
		{
			if (!screenshotMode.FiltersCurrentEvent)
			{
				devToolStarter.DevToolStarterOnGUI();
			}
			layers.LayerStackOnGui();
			if (!screenshotMode.FiltersCurrentEvent)
			{
				Messages.MessagesDoGUI();
				DragSliderManager.DragSlidersOnGUI();
				feedbackFloaters.FeedbackOnGUI();
				TooltipHandler.DoTooltipGUI();
			}
			LogPane.LogPaneOnGui();
		}
		LongEventHandler.LongEventsOnGUI();
		NoiseDebugUI.NoiseDebugOnGUI();
		Debug.developerConsoleVisible = false;
		Text.EndOfFrame();
	}

	public virtual void UIRootUpdate()
	{
		layers.LayersUpdate();
	}
}
