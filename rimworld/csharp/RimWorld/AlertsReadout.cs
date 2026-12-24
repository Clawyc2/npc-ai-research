using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class AlertsReadout
{
	private const int StartTickDelay = 600;

	public const float AlertListWidth = 164f;

	private HashSet<Alert> activeAlerts = new HashSet<Alert>();

	private int curAlertIndex;

	private readonly List<Alert> AllAlerts = new List<Alert>();

	private static int AlertCycleLength = 20;

	private static readonly AlertPriority[] PriosInDrawOrder = new AlertPriority[3]
	{
		AlertPriority.Critical,
		AlertPriority.High,
		AlertPriority.Medium
	};

	public AlertsReadout()
	{
		foreach (Type item in typeof(Alert).AllSubclasses())
		{
			AllAlerts.Add((Alert)Activator.CreateInstance(item));
		}
	}

	public void AlertsReadoutUpdate()
	{
		if (Find.TickManager.tickCount < 600)
		{
			return;
		}
		curAlertIndex++;
		if (curAlertIndex >= AlertCycleLength)
		{
			curAlertIndex = 0;
		}
		for (int i = curAlertIndex; i < AllAlerts.Count; i += AlertCycleLength)
		{
			if (AllAlerts[i].Active)
			{
				if (!activeAlerts.Contains(AllAlerts[i]))
				{
					activeAlerts.Add(AllAlerts[i]);
					AllAlerts[i].Notify_Started();
				}
			}
			else if (activeAlerts.Contains(AllAlerts[i]))
			{
				activeAlerts.Remove(AllAlerts[i]);
			}
		}
		foreach (Alert activeAlert in activeAlerts)
		{
			activeAlert.AlertActiveUpdate();
		}
	}

	public void AlertsReadoutOnGUI()
	{
		if (activeAlerts.Count == 0)
		{
			return;
		}
		Alert alert = null;
		AlertPriority alertPriority = AlertPriority.Critical;
		bool flag = false;
		float num = Find.LetterStack.LastTopY - (float)activeAlerts.Count * 28f;
		float num2 = num;
		if (num2 < 0f)
		{
			num2 = 0f;
		}
		AlertPriority[] priosInDrawOrder = PriosInDrawOrder;
		AlertPriority prio;
		for (int i = 0; i < priosInDrawOrder.Length; i++)
		{
			prio = priosInDrawOrder[i];
			IEnumerable<Alert> enumerable = activeAlerts.Where((Alert item) => item.priority == prio);
			foreach (Alert item in enumerable)
			{
				if (!flag)
				{
					alertPriority = prio;
					flag = true;
				}
				Rect rect = item.DrawAt(num2, prio != alertPriority);
				if (rect.Contains(Event.current.mousePosition))
				{
					alert = item;
				}
				num2 += rect.height;
			}
		}
		Rect rect2 = new Rect((float)Screen.width - 154f, num, 154f, num2 - num);
		TutorUIHighlighter.HighlightOpportunity("Alerts", rect2);
		alert?.DrawInfoPane();
	}
}
