using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public static class TooltipHandler
{
	private static Dictionary<int, ActiveTip> activeTips = new Dictionary<int, ActiveTip>();

	private static List<int> dyingTips = new List<int>(32);

	private static float TooltipDelay = 0.45f;

	public static void ClearTooltipsFrom(Rect rect)
	{
		if (Event.current.type != EventType.Repaint || !rect.Contains(Event.current.mousePosition))
		{
			return;
		}
		dyingTips.Clear();
		foreach (KeyValuePair<int, ActiveTip> activeTip in activeTips)
		{
			if (activeTip.Value.lastTriggerFrame == Time.frameCount)
			{
				dyingTips.Add(activeTip.Key);
			}
		}
		foreach (int dyingTip in dyingTips)
		{
			activeTips.Remove(dyingTip);
		}
	}

	public static void TipRegion(Rect rect, TipSignal tip)
	{
		if (Event.current.type == EventType.Repaint && rect.Contains(Event.current.mousePosition))
		{
			if (DebugDrawSettings.drawTooltipEdges)
			{
				GenUI.DrawBox(rect, 1);
			}
			if (!activeTips.ContainsKey(tip.uniqueId))
			{
				ActiveTip value = new ActiveTip(tip);
				activeTips.Add(tip.uniqueId, value);
				activeTips[tip.uniqueId].firstTriggerTime = Time.realtimeSinceStartup;
			}
			activeTips[tip.uniqueId].lastTriggerFrame = Time.frameCount;
			activeTips[tip.uniqueId].signal.text = tip.text;
		}
	}

	public static void DoTooltipGUI()
	{
		DrawActiveTips();
		if (Event.current.type == EventType.Repaint)
		{
			CleanActiveTooltips();
		}
	}

	private static void DrawActiveTips()
	{
		List<ActiveTip> list = new List<ActiveTip>();
		foreach (KeyValuePair<int, ActiveTip> activeTip in activeTips)
		{
			if ((double)Time.realtimeSinceStartup > activeTip.Value.firstTriggerTime + (double)TooltipDelay)
			{
				list.Add(activeTip.Value);
			}
		}
		list.Sort(CompareTooltipsByPriority);
		float num = 0f;
		foreach (ActiveTip item in list)
		{
			num += item.DrawTooltip(num);
			num += 2f;
		}
	}

	private static void CleanActiveTooltips()
	{
		dyingTips.Clear();
		foreach (KeyValuePair<int, ActiveTip> activeTip in activeTips)
		{
			if (activeTip.Value.lastTriggerFrame != Time.frameCount)
			{
				dyingTips.Add(activeTip.Key);
			}
		}
		foreach (int dyingTip in dyingTips)
		{
			activeTips.Remove(dyingTip);
		}
	}

	private static int CompareTooltipsByPriority(ActiveTip A, ActiveTip B)
	{
		if (A.signal.priority == B.signal.priority)
		{
			return 0;
		}
		if (A.signal.priority == TooltipPriority.Pawn)
		{
			return -1;
		}
		if (B.signal.priority == TooltipPriority.Pawn)
		{
			return 1;
		}
		return 0;
	}
}
