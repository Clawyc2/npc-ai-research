using UnityEngine;
using Verse;

namespace RimWorld;

public static class PawnHairColors
{
	public static Color RandomHairColor(Color skinColor)
	{
		if (Rand.Value < 0.02f)
		{
			return new Color(Rand.Value, Rand.Value, Rand.Value);
		}
		if (PawnSkinColors.IsDarkSkin(skinColor) || Rand.Value < 0.5f)
		{
			float value = Rand.Value;
			if (value < 0.25f)
			{
				return new Color(0.2f, 0.2f, 0.2f);
			}
			if (value < 0.5f)
			{
				return new Color(0.31f, 0.28f, 0.26f);
			}
			if (value < 0.75f)
			{
				return new Color(0.25f, 0.2f, 0.15f);
			}
			return new Color(0.3f, 0.2f, 0.1f);
		}
		float value2 = Rand.Value;
		if (value2 < 0.25f)
		{
			return new Color(0.3529412f, 0.22745098f, 0.1254902f);
		}
		if (value2 < 0.5f)
		{
			return new Color(44f / 85f, 0.3254902f, 0.18431373f);
		}
		if (value2 < 0.75f)
		{
			return new Color(0.75686276f, 0.57254905f, 1f / 3f);
		}
		return new Color(79f / 85f, 0.7921569f, 52f / 85f);
	}
}
