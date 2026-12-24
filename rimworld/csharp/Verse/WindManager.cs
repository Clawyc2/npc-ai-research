using System.Collections.Generic;
using UnityEngine;
using Verse.Noise;

namespace Verse;

public static class WindManager
{
	private const float AmplitudeMultiplier = 0.35f;

	private const float FrequencyMultiplier = 0.025f;

	private static List<Material> plantMaterials = new List<Material>();

	private static Perlin perlin = new Perlin(0.009999999776482582, 2.0, 0.5, 2, 1234, QualityMode.Medium);

	public static void UpdateWindVector()
	{
		float curWindIntensity = Find.WeatherManager.CurWindIntensity;
		float num = Find.TickManager.tickCount;
		float num2 = Mathf.Lerp(0.025f, curWindIntensity * 0.025f, 0.5f);
		Vector4 vector = new Vector4((float)perlin.GetValue(num * num2, 0.0, 0.0), 0f, (float)perlin.GetValue(num * num2 * 1.01f, 0.0, 0.0), num);
		vector.z *= 0.5f;
		vector *= curWindIntensity * 0.35f;
		foreach (Material plantMaterial in plantMaterials)
		{
			plantMaterial.SetVector("_WindVector", vector);
		}
	}

	public static void Notify_PlantMaterialCreated(Material newMat)
	{
		plantMaterials.Add(newMat);
	}
}
