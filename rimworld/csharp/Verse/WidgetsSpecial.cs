using UnityEngine;
using Verse.Sound;

namespace Verse;

public static class WidgetsSpecial
{
	private const int IconSize = 22;

	private const int MouseoverContentOffset = 2;

	private static readonly Texture2D IconButBG = ContentFinder<Texture2D>.Get("UI/Widgets/TabButBG");

	private static readonly Texture2D IconButBorder = ContentFinder<Texture2D>.Get("UI/Widgets/TabButBorder");

	private static readonly Texture2D IconBarTex = ContentFinder<Texture2D>.Get("UI/Widgets/TabBar");

	public static bool IconButton(Rect rect, string label, Texture2D icon)
	{
		return IconButton(rect, label, icon, 0f);
	}

	public static bool IconButton(Rect butRect, string label, Texture2D icon, float barPercent)
	{
		bool flag = false;
		if (butRect.Contains(Event.current.mousePosition))
		{
			flag = true;
			GUI.color = GenUI.MouseoverColor;
		}
		MouseoverSounds.DoRegion(butRect, MouseoverSoundType.Thump);
		Widgets.DrawShadowAround(butRect);
		Widgets.DrawAtlas(butRect, IconButBG);
		GUI.color = Color.white;
		if (barPercent > 0.001f)
		{
			Widgets.FillableBar(butRect, barPercent, IconBarTex, doBlackBorder: false, null);
		}
		Widgets.DrawAtlas(butRect, IconButBorder);
		float num = 0f;
		if (icon != null)
		{
			num = butRect.height / 2f - 11f;
			Rect position = new Rect(butRect.x + num, butRect.y + num, 22f, 22f);
			if (flag)
			{
				position.x += 2f;
				position.y -= 2f;
			}
			GUI.DrawTexture(position, icon);
		}
		Rect rect = new Rect(butRect);
		rect.x += num * 2f + 22f;
		if (flag)
		{
			rect.x += 2f;
			rect.y -= 2f;
		}
		Text.Alignment = TextAnchor.MiddleLeft;
		Text.Font = GameFont.Small;
		Widgets.Label(rect, label);
		Text.Alignment = TextAnchor.UpperLeft;
		return Widgets.InvisibleButton(butRect);
	}
}
