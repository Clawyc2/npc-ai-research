using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld;

public static class DateReadout
{
	private static string dateString;

	private static int dateStringDay;

	private static readonly List<string> fastHourStrings;

	static DateReadout()
	{
		dateStringDay = -1;
		fastHourStrings = new List<string>();
		for (int i = 0; i < 24; i++)
		{
			fastHourStrings.Add(i + "h");
		}
	}

	public static void DateOnGUI(Rect dateRect)
	{
		if (dateRect.Contains(Event.current.mousePosition))
		{
			Widgets.DrawHighlight(dateRect);
		}
		GUI.BeginGroup(dateRect);
		Text.Font = GameFont.Small;
		Text.Alignment = TextAnchor.MiddleCenter;
		float num = dateRect.height - 22f;
		float top = num;
		float num2 = dateRect.width * 1f / 6f;
		Text.Font = GameFont.Small;
		Rect rect = new Rect(num2 - 50f, 0f, 100f, num);
		Widgets.Label(rect, fastHourStrings[GenTime.HourInt]);
		Text.Font = GameFont.Tiny;
		Rect rect2 = new Rect(num2 - 50f, top, 100f, 22f);
		Widgets.Label(rect2, "ClockTime".Translate());
		num2 = dateRect.width * 3f / 6f;
		Text.Font = GameFont.Small;
		Rect rect3 = new Rect(num2 - 50f, 0f, 100f, num);
		if (GenDate.DaysPassed != dateStringDay)
		{
			dateString = GenDate.MonthDateShortStringCurrent;
			dateStringDay = GenDate.DaysPassed;
		}
		Widgets.Label(rect3, dateString);
		Text.Font = GameFont.Tiny;
		Rect rect4 = new Rect(num2 - 50f, top, 100f, 22f);
		Widgets.Label(rect4, "ClockDate".Translate());
		num2 = dateRect.width * 5f / 6f;
		Text.Font = GameFont.Small;
		Rect rect5 = new Rect(num2 - 50f, 0f, 100f, num);
		Widgets.Label(rect5, GenString.NumberString(GenDate.YearsPassed + 1));
		Text.Font = GameFont.Tiny;
		Rect rect6 = new Rect(num2 - 50f, top, 100f, 22f);
		Widgets.Label(rect6, "ClockYear".Translate());
		Text.Alignment = TextAnchor.UpperLeft;
		GUI.EndGroup();
		TooltipHandler.TipRegion(dateRect, new TipSignal(() => "DateReadoutTip".Translate(GenDate.DaysPassed + 1, 15), 86423));
	}
}
