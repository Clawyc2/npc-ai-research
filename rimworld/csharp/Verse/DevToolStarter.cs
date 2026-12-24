using System.Collections.Generic;
using RimWorld;
using UnityEngine;

namespace Verse;

public class DevToolStarter
{
	public const KeyCode DebugActionsMenuKey = KeyCode.Slash;

	public const KeyCode EditInspectorKey = KeyCode.Quote;

	public const KeyCode EditInspectSettingsKey = KeyCode.RightBracket;

	public void DevToolStarterOnGUI()
	{
		if (!Prefs.DevMode)
		{
			return;
		}
		Vector2 vector = new Vector2((float)Screen.width * (2f / 3f), 3f);
		WidgetRow widgetRow = new WidgetRow(vector.x, vector.y);
		if (widgetRow.DoIconButton(ButtonTex.OpenPackageEditor, "Open the package editor.\n\nThis lets you edit game data while the game is running.") || (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Backslash))
		{
			List<FloatMenuOption> list = new List<FloatMenuOption>();
			FloatMenuOption item = new FloatMenuOption("SoundDef", delegate
			{
				Find.LayerStack.Add(new EditWindow_PackageEditor<SoundDef>());
			});
			list.Add(item);
			item = new FloatMenuOption("HairDef", delegate
			{
				Find.LayerStack.Add(new EditWindow_PackageEditor<HairDef>());
			});
			list.Add(item);
			Find.LayerStack.Add(new Layer_FloatMenu(list));
			Event.current.Use();
		}
		if (widgetRow.DoIconButton(ButtonTex.OpenInspectSettings, "Open the view settings.\n\nThis lets you see special debug visuals.") || (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.RightBracket))
		{
			if (!Find.LayerStack.TryClose(typeof(Dialog_DebugDrawSettingsMenu)))
			{
				Find.LayerStack.Add(new Dialog_DebugDrawSettingsMenu());
			}
			Event.current.Use();
		}
		if (Game.Mode == GameMode.OnMap)
		{
			if (widgetRow.DoIconButton(ButtonTex.OpenDebugActionsMenu, "Open debug actions menu.\n\nThis lets you spawn items and force various events.") || (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Slash))
			{
				if (!Find.LayerStack.TryClose(typeof(Dialog_DebugActionsMenu)))
				{
					Find.LayerStack.Add(new Dialog_DebugActionsMenu());
				}
				Event.current.Use();
			}
			if (widgetRow.DoIconButton(ButtonTex.OpenInspector, "Open the inspector.\n\nThis lets you inspect what's happening in the game, down to individual variables.") || (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Quote))
			{
				if (!Find.LayerStack.TryClose(typeof(EditWindow_DebugInspector)))
				{
					Find.LayerStack.Add(new EditWindow_DebugInspector());
				}
				Event.current.Use();
			}
			if (widgetRow.DoIconButton(ButtonTex.ToggleGodMode, "Toggle god mode.\n\nWhen god mode is on, you can build stuff instantly, for free, and sell things that aren't yours.") || (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Semicolon))
			{
				Game.godModeOn = !Game.godModeOn;
				Event.current.Use();
			}
		}
		if (Game.godModeOn)
		{
			Text.Font = GameFont.Tiny;
			Widgets.Label(new Rect(vector.x, vector.y + 25f, 200f, 100f), "God mode");
		}
	}
}
