using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse.Sound;

namespace Verse;

public static class TabDrawer
{
	private const float MaxTabWidth = 200f;

	private const float TabHeight = 32f;

	private const float TabHoriztonalOverlap = 10f;

	public static TabRecord DrawTabs(Rect baseRect, IEnumerable<TabRecord> tabsEnum)
	{
		List<TabRecord> tabList = tabsEnum.ToList();
		TabRecord tabRecord = null;
		TabRecord tabRecord2 = tabList.Where((TabRecord t) => t.selected).FirstOrDefault();
		if (tabRecord2 == null)
		{
			Debug.LogWarning("Drew tabs without any being selected.");
			return tabList[0];
		}
		float num = baseRect.width + (float)(tabList.Count - 1) * 10f;
		float tabWidth = num / (float)tabList.Count;
		if (tabWidth > 200f)
		{
			tabWidth = 200f;
		}
		Rect position = new Rect(baseRect);
		position.y -= 32f;
		position.height = 9999f;
		GUI.BeginGroup(position);
		Text.Alignment = TextAnchor.MiddleCenter;
		Text.Font = GameFont.Small;
		Func<TabRecord, Rect> func = delegate(TabRecord tab)
		{
			int num2 = tabList.IndexOf(tab);
			float left = (float)num2 * (tabWidth - 10f);
			return new Rect(left, 1f, tabWidth, 32f);
		};
		List<TabRecord> list = tabList.ListFullCopy();
		list.Remove(tabRecord2);
		list.Add(tabRecord2);
		TabRecord tabRecord3 = null;
		List<TabRecord> list2 = list.ListFullCopy();
		list2.Reverse();
		foreach (TabRecord item in list2)
		{
			Rect rect = func(item);
			if (tabRecord3 == null && rect.Contains(Event.current.mousePosition))
			{
				tabRecord3 = item;
			}
			MouseoverSounds.DoRegion(rect);
			if (Widgets.InvisibleButton(rect))
			{
				tabRecord = item;
			}
		}
		foreach (TabRecord item2 in list)
		{
			Rect rect2 = func(item2);
			item2.Draw(rect2);
		}
		Text.Alignment = TextAnchor.UpperLeft;
		GUI.EndGroup();
		if (tabRecord != null)
		{
			SoundDefOf.SubmenuSelect.PlayOneShotOnCamera();
			if (tabRecord.clickedAction != null)
			{
				tabRecord.clickedAction();
			}
		}
		return tabRecord;
	}
}
