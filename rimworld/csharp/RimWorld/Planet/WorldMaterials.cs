using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld.Planet;

public static class WorldMaterials
{
	private const float TempRange = 50f;

	private const float ElevationMax = 5000f;

	private const float RainfallMax = 5000f;

	public static Material matHill;

	public static Material matMountain;

	private static int NumMatsPerMode;

	public static Material OverlayModeMatOcean;

	private static Material[] matsFertility;

	private static readonly Color[] FertilitySpectrum;

	private static Material[] matsTemperature;

	private static readonly Color[] TemperatureSpectrum;

	private static Material[] matsElevation;

	private static readonly Color[] ElevationSpectrum;

	private static Material[] matsRainfall;

	private static readonly Color[] RainfallSpectrum;

	static WorldMaterials()
	{
		matHill = MaterialPool.MatFrom("World/Hill");
		matMountain = MaterialPool.MatFrom("World/Mountain");
		NumMatsPerMode = 50;
		OverlayModeMatOcean = MaterialMaker.NewSolidColorMaterial(new Color(0.09f, 0.18f, 0.2f), MatBases.Transparent);
		FertilitySpectrum = new Color[2]
		{
			new Color(0f, 1f, 0f, 0f),
			new Color(0f, 1f, 0f, 0.5f)
		};
		TemperatureSpectrum = new Color[8]
		{
			new Color(1f, 1f, 1f),
			new Color(0f, 0f, 1f),
			new Color(0.25f, 0.25f, 1f),
			new Color(0.6f, 0.6f, 1f),
			new Color(0.5f, 0.5f, 0.5f),
			new Color(0.5f, 0.3f, 0f),
			new Color(1f, 0.6f, 0.18f),
			new Color(1f, 0f, 0f)
		};
		ElevationSpectrum = new Color[4]
		{
			new Color(0.224f, 0.18f, 0.15f),
			new Color(0.447f, 0.369f, 0.298f),
			new Color(0.6f, 0.6f, 0.6f),
			new Color(1f, 1f, 1f)
		};
		RainfallSpectrum = new Color[12]
		{
			new Color(0.9f, 0.9f, 0.9f),
			new ColorInt(190, 190, 190).ToColor,
			new Color(0.58f, 0.58f, 0.58f),
			new ColorInt(196, 112, 110).ToColor,
			new ColorInt(200, 179, 150).ToColor,
			new ColorInt(255, 199, 117).ToColor,
			new ColorInt(255, 255, 84).ToColor,
			new ColorInt(145, 255, 253).ToColor,
			new ColorInt(0, 255, 0).ToColor,
			new ColorInt(63, 198, 55).ToColor,
			new ColorInt(13, 150, 5).ToColor,
			new ColorInt(5, 112, 94).ToColor
		};
		GenerateMats(ref matsFertility, FertilitySpectrum, NumMatsPerMode);
		GenerateMats(ref matsTemperature, TemperatureSpectrum, NumMatsPerMode);
		GenerateMats(ref matsElevation, ElevationSpectrum, NumMatsPerMode);
		GenerateMats(ref matsRainfall, RainfallSpectrum, NumMatsPerMode);
	}

	private static void GenerateMats(ref Material[] mats, Color[] colorSpectrum, int numMats)
	{
		mats = new Material[numMats];
		for (int i = 0; i < numMats; i++)
		{
			mats[i] = MatsFromSpectrum.Get(colorSpectrum, (float)i / (float)numMats);
		}
	}

	public static Material MatForFertilityOverlay(float fert)
	{
		int value = Mathf.FloorToInt(fert * (float)NumMatsPerMode);
		return matsFertility[Mathf.Clamp(value, 0, NumMatsPerMode - 1)];
	}

	public static Material MatForTemperature(float temp)
	{
		float num = Mathf.InverseLerp(-50f, 50f, temp);
		int value = Mathf.FloorToInt(num * (float)NumMatsPerMode);
		return matsTemperature[Mathf.Clamp(value, 0, NumMatsPerMode - 1)];
	}

	public static Material MatForElevation(float elev)
	{
		float num = Mathf.InverseLerp(0f, 5000f, elev);
		int value = Mathf.FloorToInt(num * (float)NumMatsPerMode);
		return matsElevation[Mathf.Clamp(value, 0, NumMatsPerMode - 1)];
	}

	public static Material MatForRainfallOverlay(float rain)
	{
		float num = Mathf.InverseLerp(0f, 5000f, rain);
		int value = Mathf.FloorToInt(num * (float)NumMatsPerMode);
		return matsRainfall[Mathf.Clamp(value, 0, NumMatsPerMode - 1)];
	}
}
