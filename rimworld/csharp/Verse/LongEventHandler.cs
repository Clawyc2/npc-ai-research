using System;
using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public static class LongEventHandler
{
	private class QueuedLongEvent
	{
		public Action eventAction;

		public string eventText = string.Empty;

		public int framesUntilEvent = 1;
	}

	private static Queue<QueuedLongEvent> eventQueue = new Queue<QueuedLongEvent>();

	private static QueuedLongEvent displayingEvent = null;

	private static readonly Vector2 GUIRectSize = new Vector2(240f, 75f);

	public static void QueueLongEvent(Action newEventAction, string newEventText)
	{
		QueuedLongEvent queuedLongEvent = new QueuedLongEvent();
		queuedLongEvent.eventAction = newEventAction;
		queuedLongEvent.eventText = newEventText;
		queuedLongEvent.framesUntilEvent = 2;
		eventQueue.Enqueue(queuedLongEvent);
	}

	public static void LongEventsOnGUI()
	{
		if (displayingEvent != null)
		{
			float num = Screen.width / 2;
			Vector2 gUIRectSize = GUIRectSize;
			float left = num - gUIRectSize.x / 2f;
			float num2 = (float)Screen.height * 0.5f;
			Vector2 gUIRectSize2 = GUIRectSize;
			float top = num2 - gUIRectSize2.y / 2f;
			Vector2 gUIRectSize3 = GUIRectSize;
			float x = gUIRectSize3.x;
			Vector2 gUIRectSize4 = GUIRectSize;
			Rect rect = new Rect(left, top, x, gUIRectSize4.y);
			Widgets.DrawWindow(rect);
			Text.Alignment = TextAnchor.MiddleCenter;
			Text.Font = GameFont.Small;
			Widgets.Label(rect, displayingEvent.eventText);
			Text.Alignment = TextAnchor.UpperLeft;
			GenUI.AbsorbAllInput();
		}
	}

	public static void LongEventsUpdate()
	{
		if (displayingEvent != null)
		{
			displayingEvent.framesUntilEvent--;
			if (displayingEvent.framesUntilEvent == 0)
			{
				displayingEvent.eventAction();
			}
			if (displayingEvent.framesUntilEvent < 0)
			{
				displayingEvent = null;
			}
		}
		if (displayingEvent == null && eventQueue.Count > 0)
		{
			displayingEvent = eventQueue.Dequeue();
		}
	}
}
