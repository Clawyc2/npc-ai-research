using System;
using UnityEngine;
using Verse;
using Verse.Noise;

namespace RimWorld.Planet;

public static class WorldGenerator_Grid
{
	private const float OceanChancePerSide = 0.5f;

	private const float EdgeOceanSpan = 0.2f;

	private const float ElevationFrequencyMicro = 0.035f;

	private const float ElevationFrequencyMacro = 0.012f;

	private const float ElevationMacroFactorFrequency = 0.12f;

	private const float TemperatureOffsetFrequency = 0.018f;

	private const float TemperatureOffsetFactor = 4f;

	private const float ElevationTempReductionStartAlt = 250f;

	private const float ElevationTempReductionEndAlt = 5000f;

	private const float MaxElevationTempReduction = 40f;

	private const float RainfallOffsetFrequency = 0.013f;

	private const float RainfallFactor = 4000f;

	private const float RainfallStartFallAltitude = 500f;

	private const float RainfallFinishFallAltitude = 5000f;

	private const float FertilityTempMinimum = -15f;

	private const float FertilityTempOptimal = 30f;

	private const float FertilityTempMaximum = 50f;

	private static ModuleBase noiseElevation;

	private static ModuleBase noiseTemperatureOffset;

	private static ModuleBase noiseRainfall;

	private static readonly FloatRange ElevationRange = new FloatRange(-500f, 5000f);

	private static readonly FloatRange TempRangeEquatorToPole = new FloatRange(35f, -35f);

	public static void GenerateGridIntoCurrentWorld(string seedString)
	{
		Current.World.grid = new WorldGrid();
		int seed = GenText.StableStringHash(seedString);
		Rand.Seed = seed;
		NoiseDebugUI.RenderSize = Current.World.Size;
		float num = 1f / ((float)Current.World.Size.x / 200f);
		ModuleBase lhs = new Perlin(0.035f * num, 2.0, 0.4000000059604645, 6, Rand.Range(0, int.MaxValue), QualityMode.High);
		ModuleBase lhs2 = new RidgedMultifractal(0.012f * num, 2.0, 6, Rand.Range(0, int.MaxValue), QualityMode.High);
		ModuleBase input = new Perlin(0.12f * num, 2.0, 0.5, 5, Rand.Range(0, int.MaxValue), QualityMode.High);
		input = new ScaleBias(0.5, 0.5, input);
		lhs2 = new Multiply(lhs2, input);
		float num2 = Rand.Range(0.4f, 0.6f);
		noiseElevation = new Blend(lhs, lhs2, new Const(num2));
		noiseElevation = new ScaleBias(0.5, 0.5, noiseElevation);
		noiseElevation = new Power(noiseElevation, new Const(3.0));
		for (int i = 0; i < 4; i++)
		{
			if (Rand.Value < 0.5f)
			{
				ModuleBase input2 = new DistFromAxis((float)Find.World.Size.x * 0.2f);
				input2 = new Clamp(0.0, 1.0, input2);
				switch (i)
				{
				case 1:
					input2 = new Translate(-Find.World.Size.x, 0.0, 0.0, input2);
					break;
				case 2:
					input2 = new Rotate(0.0, 90.0, 0.0, input2);
					break;
				case 3:
					input2 = new Rotate(0.0, 90.0, 0.0, input2);
					input2 = new Translate(0.0, 0.0, -Current.World.Size.z, input2);
					break;
				}
				noiseElevation = new Multiply(noiseElevation, input2);
			}
		}
		double scale = ElevationRange.Span;
		FloatRange elevationRange = ElevationRange;
		noiseElevation = new ScaleBias(scale, elevationRange.min, noiseElevation);
		noiseTemperatureOffset = new Perlin(0.018f * num, 2.0, 0.5, 6, Rand.Range(0, int.MaxValue), QualityMode.High);
		noiseTemperatureOffset = new Multiply(noiseTemperatureOffset, new Const(4.0));
		ModuleBase input3 = new Perlin(0.015f * num, 2.0, 0.5, 6, Rand.Range(0, int.MaxValue), QualityMode.High);
		input3 = new ScaleBias(0.5, 0.5, input3);
		NoiseDebugUI.StoreNoiseRender(input3, "basePerlin");
		float num3 = 1f / Find.World.DegreesPerSquare;
		SimpleCurve simpleCurve = new SimpleCurve();
		simpleCurve.AddPoint(0f, 1.12f);
		simpleCurve.AddPoint(25f * num3, 0.94f);
		simpleCurve.AddPoint(45f * num3, 0.7f);
		simpleCurve.AddPoint(70f * num3, 0.3f);
		simpleCurve.AddPoint(80f * num3, 0.05f);
		ModuleBase input4 = new CurveFromAxis(simpleCurve);
		input4 = new Rotate(0.0, 90.0, 0.0, input4);
		NoiseDebugUI.StoreNoiseRender(input4, "latCurve");
		noiseRainfall = new Multiply(input3, input4);
		float num4 = 0.00022222222f;
		float num5 = -500f * num4;
		ModuleBase input5 = new ScaleBias(num4, num5, noiseElevation);
		input5 = new ScaleBias(-1.0, 1.0, input5);
		input5 = new Clamp(0.0, 1.0, input5);
		NoiseDebugUI.StoreNoiseRender(input5, "elevationRainfallEffect");
		noiseRainfall = new Multiply(noiseRainfall, input5);
		Func<double, double> processor = delegate(double val)
		{
			if (val < 0.12)
			{
				val = (val + 0.12) / 2.0;
				if (val < 0.03)
				{
					val = (val + 0.03) / 2.0;
				}
				return val;
			}
			return val;
		};
		noiseRainfall = new Arbitrary(noiseRainfall, processor);
		noiseRainfall = new Clamp(0.0, 999.0, noiseRainfall);
		NoiseDebugUI.StoreNoiseRender(noiseRainfall, "noiseRainfall before mm");
		noiseRainfall = new ScaleBias(4000.0, 0.0, noiseRainfall);
		foreach (IntVec2 allSquare in Current.World.AllSquares)
		{
			WorldSquare sqDef = GenerateWorldSquareFor(allSquare);
			Current.World.grid.Set(allSquare, sqDef);
		}
	}

	private static WorldSquare GenerateWorldSquareFor(IntVec2 sq)
	{
		WorldSquare worldSquare = new WorldSquare();
		worldSquare.elevation = noiseElevation.GetValue(sq);
		if (worldSquare.elevation < 300f)
		{
			worldSquare.hilliness = Hilliness.Flat;
		}
		else if (worldSquare.elevation < 1500f)
		{
			switch (Rand.Range(0, 4))
			{
			case 0:
				worldSquare.hilliness = Hilliness.Flat;
				break;
			case 1:
				worldSquare.hilliness = Hilliness.SmallHills;
				break;
			case 2:
				worldSquare.hilliness = Hilliness.LargeHills;
				break;
			case 3:
				worldSquare.hilliness = Hilliness.Mountains;
				break;
			}
		}
		else
		{
			worldSquare.hilliness = Hilliness.Mountains;
		}
		float num = BaseTemperatureAtLatitude(Find.World.LongLatOf(sq).y);
		num -= TemperatureReductionAtElevation(worldSquare.elevation);
		num += noiseTemperatureOffset.GetValue(sq);
		worldSquare.temperature = num;
		worldSquare.rainfall = noiseRainfall.GetValue(sq);
		worldSquare.biome = BiomeFrom(worldSquare);
		return worldSquare;
	}

	private static BiomeDef BiomeFrom(WorldSquare ws)
	{
		if (ws.elevation <= 0f)
		{
			return BiomeDefOf.Ocean;
		}
		if (ws.temperature < -20f)
		{
			return BiomeDefOf.IceSheet;
		}
		if (ws.temperature < -10f)
		{
			return BiomeDefOf.Tundra;
		}
		if (ws.rainfall < 600f)
		{
			if (ws.temperature < 0f)
			{
				return BiomeDefOf.Tundra;
			}
			return BiomeDefOf.Desert;
		}
		if (ws.rainfall < 1200f)
		{
			if (ws.temperature < -10f)
			{
				return BiomeDefOf.Tundra;
			}
			if (ws.temperature < 5f)
			{
				return BiomeDefOf.BorealForest;
			}
			if (ws.temperature < 24f)
			{
				return BiomeDefOf.TemperateForest;
			}
			if (ws.temperature < 33f)
			{
				return BiomeDefOf.AridShrubland;
			}
			return BiomeDefOf.Desert;
		}
		if (ws.rainfall < 2000f)
		{
			if (ws.temperature < 0f)
			{
				return BiomeDefOf.BorealForest;
			}
			if (ws.temperature < 20f)
			{
				return BiomeDefOf.TemperateForest;
			}
			return BiomeDefOf.AridShrubland;
		}
		if (ws.temperature < 0f)
		{
			return BiomeDefOf.BorealForest;
		}
		if (ws.temperature < 12f)
		{
			return BiomeDefOf.TemperateForest;
		}
		return BiomeDefOf.TropicalRainforest;
	}

	private static float FertilityFactorFromTemperature(float temp)
	{
		if (temp < -15f)
		{
			return 0f;
		}
		if (temp < 30f)
		{
			return Mathf.InverseLerp(-15f, 30f, temp);
		}
		if (temp < 50f)
		{
			return Mathf.InverseLerp(50f, 30f, temp);
		}
		return 0f;
	}

	private static float BaseTemperatureAtLatitude(float lat)
	{
		float f = lat / 90f;
		f = Mathf.Pow(f, 1.3f);
		return TempRangeEquatorToPole.LerpThroughRange(f);
	}

	private static float TemperatureReductionAtElevation(float elev)
	{
		if (elev < 250f)
		{
			return 0f;
		}
		float t = (elev - 250f) / 4750f;
		return Mathf.Lerp(0f, 40f, t);
	}
}
