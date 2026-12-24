using UnityEngine;
using Verse;

namespace RimWorld;

public static class SkyColors
{
	public static readonly SkyColorSet LightningFlash;

	static SkyColors()
	{
		LightningFlash = default(SkyColorSet);
		LightningFlash.sky = new Color(0.9f, 0.95f, 1f);
		LightningFlash.shadow = new Color(40f / 51f, 0.8235294f, 72f / 85f);
		LightningFlash.overlay = new Color(0.9f, 0.95f, 1f);
	}
}
