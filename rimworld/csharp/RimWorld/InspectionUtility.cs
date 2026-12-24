using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class InspectionUtility
{
	private const float HealthY = 33f;

	private const float InspectStringY = 50f;

	private static Dictionary<string, string> truncatedLabels = new Dictionary<string, string>();

	private static List<Thing> selectedThings = new List<Thing>();

	private static bool debug_inspectLengthWarned = false;

	private static bool debug_inspectStringExceptionErrored = false;

	private static List<List<Command>> comGroups = new List<List<Command>>();

	public static bool CanInspectTogether(object A, object B)
	{
		Thing thing = A as Thing;
		Thing thing2 = B as Thing;
		if (thing == null || thing2 == null)
		{
			return false;
		}
		if (thing.def.eType == EntityType.Pawn)
		{
			return false;
		}
		return thing.def == thing2.def;
	}

	public static string AdjustedLabelFor(IEnumerable<object> selected, Rect rect)
	{
		string text;
		if (selected.First() is Zone zone)
		{
			text = zone.zoneName;
		}
		else
		{
			selectedThings.Clear();
			foreach (object item2 in selected)
			{
				if (item2 is Thing item)
				{
					selectedThings.Add(item);
				}
			}
			if (selectedThings.Count == 1)
			{
				text = selectedThings[0].Label;
			}
			else
			{
				IEnumerable<IGrouping<string, Thing>> source = from th in selectedThings
					group th by th.Label.Split(' ')[0] into g
					select (g);
				text = ((source.Count() <= 1) ? (selectedThings[0].Label.Split(' ')[0] + " x" + selectedThings.Count) : "(various)");
			}
		}
		string value = text;
		Text.Font = GameFont.Medium;
		if (Text.CalcSize(text).x > rect.width - 15f && !truncatedLabels.TryGetValue(text, out value))
		{
			value = text;
			bool flag = false;
			while (Text.CalcSize(value).x > rect.width - 15f)
			{
				flag = true;
				value = value.Substring(0, value.Length - 1);
			}
			if (flag)
			{
				value += "...";
			}
			truncatedLabels.Add(text, value);
		}
		return value;
	}

	private static HealthState HealthStateOf(Thing t)
	{
		if (!t.def.useStandardHealth)
		{
			return HealthState.Full;
		}
		if (t.health >= t.def.maxHealth)
		{
			return HealthState.Full;
		}
		if ((float)t.health > (float)t.def.maxHealth * 0.5f)
		{
			return HealthState.LightDamage;
		}
		if (t.health > 1)
		{
			return HealthState.HeavyDamage;
		}
		return HealthState.Dead;
	}

	public static void DrawHealthFor(Thing t)
	{
		Pawn pawn = t as Pawn;
		if (!t.def.useStandardHealth && pawn == null)
		{
			return;
		}
		Text.Font = GameFont.Small;
		Rect rect = new Rect(0f, 33f, 200f, 50f);
		if (pawn == null)
		{
			int num = pawn?.healthTracker.MaxHealth ?? t.def.maxHealth;
			Color color = Color.white;
			if (HealthStateOf(t) == HealthState.LightDamage)
			{
				color = Color.yellow;
			}
			if (HealthStateOf(t) == HealthState.HeavyDamage)
			{
				color = Color.red;
			}
			if (HealthStateOf(t) == HealthState.Dead)
			{
				color = Color.grey;
			}
			GUI.color = color;
			Widgets.Label(rect, t.health + " / " + num);
		}
		else
		{
			GUI.color = Color.white;
			Widgets.Label(rect, HealthUtility.GetGeneralConditionLabel(pawn));
		}
		GUI.color = Color.white;
	}

	public static void DrawInspectStringFor(Thing t)
	{
		string text;
		try
		{
			text = t.GetInspectString();
		}
		catch (Exception ex)
		{
			text = "GetInspectString exception on " + t.ToString() + ":\n" + ex.Message;
			if (!debug_inspectStringExceptionErrored)
			{
				Log.Error(text);
				debug_inspectStringExceptionErrored = true;
			}
		}
		Text.Font = GameFont.Small;
		Vector2 paneInnerSize = InspectPane.PaneInnerSize;
		Rect rect = new Rect(0f, 50f, paneInnerSize.x, 100f);
		Widgets.Label(rect, text);
		if (Prefs.DevMode)
		{
			text = text.Trim();
			if (!debug_inspectLengthWarned && text.Count((char f) => f == '\n') > 4)
			{
				Log.Error(string.Concat(t, " gave an inspect string over five lines (some may be empty):\n", text, "END"));
				debug_inspectLengthWarned = true;
			}
		}
	}

	public static void DrawInspectCommandGridFor(IEnumerable<object> selectedObjects)
	{
		List<Selectable> list = selectedObjects.Where((object s) => s is Selectable).Cast<Selectable>().ToList();
		comGroups.Clear();
		foreach (Selectable item in list)
		{
			foreach (Command command2 in item.GetCommands())
			{
				bool flag = false;
				foreach (List<Command> comGroup in comGroups)
				{
					if (comGroup[0].GroupsWith(command2))
					{
						flag = true;
						comGroup.Add(command2);
						break;
					}
				}
				if (!flag)
				{
					List<Command> list2 = new List<Command>();
					list2.Add(command2);
					comGroups.Add(list2);
				}
			}
		}
		List<Command> list3 = new List<Command>();
		int count = list.Count;
		foreach (List<Command> comGroup2 in comGroups)
		{
			if (comGroup2.Count() >= count)
			{
				Command command = comGroup2.FirstOrDefault((Command opt) => !opt.disabled);
				if (command == null)
				{
					command = comGroup2.FirstOrDefault();
				}
				list3.Add(command);
			}
		}
		Vector2 paneSize = InspectPane.PaneSize;
		CommandGridDrawer.DrawCommandGrid(list3, paneSize.x + 20f, out var _, out var clickedCom);
		if (clickedCom == null)
		{
			return;
		}
		if (clickedCom.disabled)
		{
			if (!clickedCom.disabledReason.NullOrEmpty())
			{
				Messages.Message(clickedCom.disabledReason, MessageSound.Reject);
			}
		}
		else
		{
			List<Command> list4 = comGroups.First((List<Command> group) => group.FirstOrDefault((Command x) => x == clickedCom) != null);
			foreach (Command item2 in list4)
			{
				if (item2 != clickedCom && !item2.disabled && item2.InheritMultiselectClicksFrom(clickedCom))
				{
					item2.Activate();
				}
			}
			clickedCom.Activate();
		}
		Event.current.Use();
	}
}
