using System;
using UnityEngine;

namespace Verse;

public static class DialogUtility
{
	public const float BottomAreaHeight = 60f;

	private static readonly Vector2 BottomButSize = new Vector2(150f, 43f);

	public static void DoNextBackButtons(Rect winRect, string nextLabel, Action nextAct, Action backAct)
	{
		Rect innerRect = winRect.GetInnerRect(17f);
		float top = innerRect.height - 60f + 17f;
		Text.Font = GameFont.Small;
		if (backAct != null)
		{
			Vector2 bottomButSize = BottomButSize;
			float x = bottomButSize.x;
			Vector2 bottomButSize2 = BottomButSize;
			Rect butRect = new Rect(0f, top, x, bottomButSize2.y);
			if (Widgets.TextButton(butRect, "Back".Translate()))
			{
				backAct();
			}
		}
		if (nextAct != null)
		{
			float width = innerRect.width;
			Vector2 bottomButSize3 = BottomButSize;
			float left = width - bottomButSize3.x;
			Vector2 bottomButSize4 = BottomButSize;
			float x2 = bottomButSize4.x;
			Vector2 bottomButSize5 = BottomButSize;
			Rect butRect2 = new Rect(left, top, x2, bottomButSize5.y);
			if (Widgets.TextButton(butRect2, nextLabel))
			{
				nextAct();
			}
		}
	}

	public static bool DoMiddleButton(Rect winRect, string label)
	{
		Rect innerRect = winRect.GetInnerRect(17f);
		float top = innerRect.height - 60f + 17f;
		float num = innerRect.width / 2f;
		Vector2 bottomButSize = BottomButSize;
		float left = num - bottomButSize.x / 2f;
		Vector2 bottomButSize2 = BottomButSize;
		float x = bottomButSize2.x;
		Vector2 bottomButSize3 = BottomButSize;
		Rect butRect = new Rect(left, top, x, bottomButSize3.y);
		return Widgets.TextButton(butRect, label);
	}
}
