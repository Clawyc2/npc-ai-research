using UnityEngine;

namespace Verse;

public struct SkyColorSet
{
	public Color sky;

	public Color shadow;

	public Color overlay;

	public SkyColorSet(Color sky, Color shadow, Color overlay)
	{
		this.sky = sky;
		this.shadow = shadow;
		this.overlay = overlay;
	}
}
