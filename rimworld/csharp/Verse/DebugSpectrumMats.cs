using UnityEngine;

namespace Verse;

public static class DebugSpectrumMats
{
	public const int MaterialCount = 100;

	private const float Opacity = 0.25f;

	private static Material[] spectrumMats;

	private static readonly Color[] DebugSpectrum;

	static DebugSpectrumMats()
	{
		spectrumMats = new Material[100];
		DebugSpectrum = new Color[6]
		{
			new Color(0.5f, 0.3f, 0f, 0.25f),
			new Color(0f, 0f, 1f, 0.25f),
			new Color(0f, 1f, 0f, 0.25f),
			new Color(0.75f, 0f, 0f, 0.25f),
			new Color(1f, 0.6f, 0.18f, 0.25f),
			new Color(1f, 1f, 1f, 0.25f)
		};
		for (int i = 0; i < 100; i++)
		{
			spectrumMats[i] = MatsFromSpectrum.Get(DebugSpectrum, (float)i / 100f);
		}
	}

	public static Material Mat(int ind)
	{
		if (ind >= 100)
		{
			ind = 99;
		}
		if (ind < 0)
		{
			ind = 0;
		}
		return spectrumMats[ind];
	}
}
