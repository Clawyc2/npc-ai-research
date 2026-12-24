using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class OTab_History : OverviewTab
{
	private HistoryAutoRecorderGroup historyAutoRecorderGroup;

	private static readonly float graphHeight = 500f;

	private static readonly float legendLineHeight = 40f;

	private static readonly float timeLineHeight = 60f;

	private static readonly float buttonWidth = 110f;

	private static readonly float buttonHeight = 40f;

	private static readonly float buttonSpacing = 4f;

	private Vector2 graphSection = default(Vector2);

	private ExternalHistory external;

	public OTab_History()
	{
		title = "HistoryTab".Translate();
		order = 600;
		historyAutoRecorderGroup = Find.History.Groups().FirstOrDefault();
		if (historyAutoRecorderGroup != null)
		{
			graphSection = new Vector2(0f, (float)Find.TickManager.tickCount / 20000f);
		}
	}

	public override void PanelOnGUI(Rect fillRect)
	{
		Rect innerRect = fillRect.GetInnerRect(20f);
		GUI.BeginGroup(innerRect);
		Rect rect = new Rect(0f, 0f, innerRect.width, graphHeight);
		Rect legendRect = new Rect(0f, graphHeight, innerRect.width / 2f, legendLineHeight);
		Rect rect2 = new Rect(0f, legendRect.yMax, innerRect.width, timeLineHeight);
		Rect rect3 = new Rect(2f * (buttonWidth + 17f), rect2.yMax, 650f, 50f);
		Text.Font = GameFont.Small;
		Text.Alignment = TextAnchor.UpperLeft;
		History history = Find.History;
		if (external != null)
		{
			history = external.history;
		}
		float num = (float)Find.TickManager.tickCount / 20000f;
		if (external != null)
		{
			num = 0f;
			if (historyAutoRecorderGroup != null)
			{
				num = Mathf.Max(historyAutoRecorderGroup.GetMaxDay(), history.GetMaxGameEventsDay());
			}
			Widgets.Label(rect3, new GUIContent(external.AllInformation));
		}
		if (historyAutoRecorderGroup != null)
		{
			history.DrawGraph(historyAutoRecorderGroup, rect, legendRect, graphSection);
		}
		if (Widgets.TextButton(new Rect(legendRect.xMin + legendRect.width, legendRect.yMin, buttonWidth, buttonHeight), "Last30Days".Translate()))
		{
			graphSection = new Vector2(Mathf.Max(0f, num - 30f), num);
		}
		if (Widgets.TextButton(new Rect(legendRect.xMin + legendRect.width + buttonWidth + buttonSpacing, legendRect.yMin, buttonWidth, buttonHeight), "Last100Days".Translate()))
		{
			graphSection = new Vector2(Mathf.Max(0f, num - 100f), num);
		}
		if (Widgets.TextButton(new Rect(legendRect.xMin + legendRect.width + 2f * (buttonWidth + buttonSpacing), legendRect.yMin, buttonWidth, buttonHeight), "Last300Days".Translate()))
		{
			graphSection = new Vector2(Mathf.Max(0f, num - 300f), num);
		}
		if (Widgets.TextButton(new Rect(legendRect.xMin + legendRect.width + 3f * (buttonWidth + buttonSpacing), legendRect.yMin, buttonWidth, buttonHeight), "AllDays".Translate()))
		{
			graphSection = new Vector2(0f, num);
		}
		if (Widgets.TextButton(new Rect(0f, rect2.yMax, buttonWidth, buttonHeight), "SelectGraph".Translate()))
		{
			List<FloatMenuOption> list = new List<FloatMenuOption>();
			foreach (HistoryAutoRecorderGroup item in history.Groups())
			{
				HistoryAutoRecorderGroup groupLocal = item;
				list.Add(new FloatMenuOption(item.def.label, delegate
				{
					historyAutoRecorderGroup = groupLocal;
				}));
			}
			Layer_FloatMenu newLayer = new Layer_FloatMenu(list, "SelectGraph".Translate(), needSelection: false, showAbove: true);
			Find.LayerStack.Add(newLayer);
		}
		if (Prefs.DevMode && Widgets.TextButton(new Rect(buttonWidth + 17f, rect2.yMax, buttonWidth, buttonHeight), "External".Translate()))
		{
			List<FloatMenuOption> list2 = new List<FloatMenuOption>();
			foreach (FileInfo file in ExternalHistoryUtility.Files)
			{
				string name = file.Name;
				string path = file.FullName;
				list2.Add(new FloatMenuOption(name, delegate
				{
					external = ExternalHistoryUtility.Load(path);
					if (external != null)
					{
						historyAutoRecorderGroup = null;
						if (external.history != null)
						{
							historyAutoRecorderGroup = external.history.Groups().FirstOrDefault();
							graphSection = new Vector2(0f, 0f);
							if (historyAutoRecorderGroup != null)
							{
								graphSection.x = 0f;
								graphSection.y = Mathf.Max(historyAutoRecorderGroup.GetMaxDay(), external.history.GetMaxGameEventsDay());
							}
						}
						else
						{
							Log.Warning("History is null. Probably unsupported external history version.");
						}
					}
					else
					{
						Log.Warning("External history is null. Probably unsupported external history version.");
						historyAutoRecorderGroup = null;
					}
				}));
			}
			Layer_FloatMenu newLayer2 = new Layer_FloatMenu(list2, "External".Translate(), needSelection: false, showAbove: true);
			Find.LayerStack.Add(newLayer2);
		}
		GUI.EndGroup();
	}
}
