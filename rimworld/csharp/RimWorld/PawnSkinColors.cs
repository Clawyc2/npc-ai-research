using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld;

public static class PawnSkinColors
{
	public static readonly Color PaleWhiteSkin = new Color(0.9490196f, 79f / 85f, 0.8784314f);

	public static readonly Color WhiteSkin = new Color(1f, 0.9372549f, 71f / 85f);

	public static readonly Color MidSkin = new Color(1f, 0.9372549f, 63f / 85f);

	public static readonly Color LightBlackSkin = new Color(76f / 85f, 0.61960787f, 0.3529412f);

	public static readonly Color DarkBlackSkin = new Color(26f / 51f, 0.35686275f, 16f / 85f);

	public static IEnumerable<Color> StandardSkinColors
	{
		get
		{
			yield return PaleWhiteSkin;
			yield return WhiteSkin;
			yield return MidSkin;
			yield return LightBlackSkin;
			yield return DarkBlackSkin;
		}
	}

	public static bool IsDarkSkin(Color color)
	{
		float num = color.r + color.g + color.b;
		Color midSkin = MidSkin;
		float r = midSkin.r;
		Color midSkin2 = MidSkin;
		float num2 = r + midSkin2.g;
		Color midSkin3 = MidSkin;
		return num <= num2 + midSkin3.b + 0.01f;
	}

	public static bool IndistinguishableFrom(this Color colA, Color colB)
	{
		Color color = colA - colB;
		return Mathf.Abs(color.r) + Mathf.Abs(color.g) + Mathf.Abs(color.b) + Mathf.Abs(color.a) < 0.001f;
	}

	public static Color RandomSkinColor()
	{
		float value = Rand.Value;
		if (value < 0.2f)
		{
			if (Rand.Value < 0.5f)
			{
				return LightBlackSkin;
			}
			return DarkBlackSkin;
		}
		if (value < 0.5f)
		{
			return MidSkin;
		}
		if (Rand.Value < 0.3f)
		{
			return PaleWhiteSkin;
		}
		return WhiteSkin;
	}
}
