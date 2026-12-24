using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public static class ZoneColorUtility
{
	private const float ZoneOpacity = 0.09f;

	public static List<Color> zoneColors;

	private static int nextColIndex;

	static ZoneColorUtility()
	{
		zoneColors = new List<Color>();
		nextColIndex = 0;
		foreach (Color item2 in ZoneColors())
		{
			Color item = new Color(item2.r, item2.g, item2.b, 0.09f);
			zoneColors.Add(item);
		}
	}

	public static Color NextZoneColor()
	{
		Color result = zoneColors[nextColIndex];
		nextColIndex++;
		if (nextColIndex >= zoneColors.Count)
		{
			nextColIndex = 0;
		}
		return result;
	}

	private static IEnumerable<Color> ZoneColors()
	{
		yield return new Color(1f, 0f, 0f);
		yield return new Color(0f, 1f, 0f);
		yield return new Color(0f, 0f, 1f);
		yield return new Color(1f, 1f, 0f);
		yield return new Color(0f, 1f, 1f);
		yield return new Color(1f, 0f, 1f);
		yield return new Color(1f, 0.5f, 0f);
		yield return new Color(1f, 0f, 0.5f);
		yield return new Color(0.5f, 1f, 0f);
		yield return new Color(1f, 0f, 0.5f);
	}
}
