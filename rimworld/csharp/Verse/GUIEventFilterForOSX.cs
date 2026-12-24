using System.Collections.Generic;
using UnityEngine;

namespace Verse;

internal static class GUIEventFilterForOSX
{
	private static List<Event> eventsThisFrame = new List<Event>();

	private static int lastRecordedFrame = -1;

	public static void CheckRejectGUIEvent()
	{
		if (Application.platform != RuntimePlatform.OSXPlayer || (Event.current.type != 0 && Event.current.type != EventType.MouseUp))
		{
			return;
		}
		if (Time.frameCount != lastRecordedFrame)
		{
			eventsThisFrame.Clear();
			lastRecordedFrame = Time.frameCount;
		}
		for (int i = 0; i < eventsThisFrame.Count; i++)
		{
			if (EventsAreEquivalent(eventsThisFrame[i], Event.current))
			{
				RejectEvent();
			}
		}
		eventsThisFrame.Add(Event.current);
	}

	private static bool EventsAreEquivalent(Event A, Event B)
	{
		return A.button == B.button && A.keyCode == B.keyCode && A.type == B.type;
	}

	private static void RejectEvent()
	{
		if (DebugDrawSettings.logInput)
		{
			Log.Message("Frame " + Time.frameCount + ": REJECTED " + Event.current.ToStringFull());
		}
		Event.current.Use();
	}
}
