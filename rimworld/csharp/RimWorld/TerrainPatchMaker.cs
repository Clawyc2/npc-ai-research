using System.Collections.Generic;
using Verse;
using Verse.Noise;

namespace RimWorld;

public class TerrainPatchMaker
{
	public List<TerrainThreshold> thresholds = new List<TerrainThreshold>();

	public float perlinFrequency = 0.01f;

	public float perlinLacunarity = 2f;

	public float perlinPersistence = 0.5f;

	public int perlinOctaves = 6;

	[Unsaved]
	private ModuleBase noise;

	private void Init()
	{
		if (noise == null)
		{
			noise = new Perlin(perlinFrequency, perlinLacunarity, perlinPersistence, perlinOctaves, Rand.Range(0, int.MaxValue), QualityMode.Medium);
			NoiseDebugUI.RenderSize = new IntVec2(Find.Map.Size.x, Find.Map.Size.z);
			NoiseDebugUI.StoreNoiseRender(noise, "TerrainPatchMaker " + thresholds[0].terrain.defName);
		}
	}

	public void Cleanup()
	{
		noise = null;
	}

	public TerrainDef TerrainAt(IntVec3 c)
	{
		if (noise == null)
		{
			Init();
		}
		return TerrainThreshold.TerrainAtValue(thresholds, noise.GetValue(c));
	}
}
