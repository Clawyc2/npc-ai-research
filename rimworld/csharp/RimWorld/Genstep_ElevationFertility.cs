using RimWorld.Planet;
using Verse;
using Verse.Noise;

namespace RimWorld;

public class Genstep_ElevationFertility : Genstep
{
	private const float ElevationFreq = 0.021f;

	private const float FertilityFreq = 0.021f;

	private const float EdgeMountainSpan = 0.42f;

	public override void Generate()
	{
		NoiseRenderer.renderSize = new IntVec2(Find.Map.Size.x, Find.Map.Size.z);
		ModuleBase input = new Perlin(0.020999999716877937, 2.0, 0.5, 6, Rand.Range(0, int.MaxValue), QualityMode.High);
		input = new ScaleBias(0.5, 0.5, input);
		NoiseDebugUI.StoreNoiseRender(input, "elev base");
		float num = 1f;
		switch (Find.MapWorldSquare.hilliness)
		{
		case Hilliness.Flat:
			num = MapGenTuning.ElevationFactorFlat;
			break;
		case Hilliness.SmallHills:
			num = MapGenTuning.ElevationFactorSmallHills;
			break;
		case Hilliness.LargeHills:
			num = MapGenTuning.ElevationFactorLargeHills;
			break;
		case Hilliness.Mountains:
			num = MapGenTuning.ElevationFactorMountains;
			break;
		}
		input = new Multiply(input, new Const(num));
		NoiseDebugUI.StoreNoiseRender(input, "elev world-factored");
		if (Find.MapWorldSquare.hilliness == Hilliness.Mountains)
		{
			ModuleBase input2 = new DistFromAxis((float)Find.Map.Size.x * 0.42f);
			input2 = new Clamp(0.0, 1.0, input2);
			input2 = new Invert(input2);
			input2 = new ScaleBias(1.0, 1.0, input2);
			IntRot random;
			do
			{
				random = IntRot.random;
			}
			while (random == Find.World.CoastDirectionAt(MapInitData.mapWorldCoords));
			if (random == IntRot.north)
			{
				input2 = new Rotate(0.0, 90.0, 0.0, input2);
				input2 = new Translate(0.0, 0.0, -Find.Map.Size.z, input2);
			}
			else if (random == IntRot.east)
			{
				input2 = new Translate(-Find.Map.Size.x, 0.0, 0.0, input2);
			}
			else if (random == IntRot.south)
			{
				input2 = new Rotate(0.0, 90.0, 0.0, input2);
			}
			else if (!(random == IntRot.west))
			{
			}
			NoiseDebugUI.StoreNoiseRender(input2, "mountain");
			input = new Add(input, input2);
			NoiseDebugUI.StoreNoiseRender(input, "elev + mountain");
		}
		MapGenFloatGrid mapGenFloatGrid = MapGenerator.FloatGridNamed("Elevation");
		foreach (IntVec3 allCell in Find.Map.AllCells)
		{
			MapGenFloatGrid mapGenFloatGrid2;
			MapGenFloatGrid mapGenFloatGrid3 = (mapGenFloatGrid2 = mapGenFloatGrid);
			IntVec3 c;
			IntVec3 c2 = (c = allCell);
			float num2 = mapGenFloatGrid2[c];
			mapGenFloatGrid3[c2] = num2 + input.GetValue(allCell);
		}
		ModuleBase input3 = new Perlin(0.020999999716877937, 2.0, 0.5, 6, Rand.Range(0, int.MaxValue), QualityMode.High);
		input3 = new ScaleBias(0.5, 0.5, input3);
		NoiseDebugUI.StoreNoiseRender(input3, "noiseFert base");
		MapGenFloatGrid mapGenFloatGrid4 = MapGenerator.FloatGridNamed("Fertility");
		foreach (IntVec3 allCell2 in Find.Map.AllCells)
		{
			mapGenFloatGrid4[allCell2] = input3.GetValue(allCell2);
		}
	}
}
