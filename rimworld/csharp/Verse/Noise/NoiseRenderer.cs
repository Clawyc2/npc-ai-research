using UnityEngine;

namespace Verse.Noise;

public static class NoiseRenderer
{
	public static IntVec2 renderSize = new IntVec2(200, 200);

	private static Color[] spectrum = new Color[4]
	{
		Color.black,
		Color.blue,
		Color.green,
		Color.white
	};

	public static Texture2D NoiseRendered(ModuleBase noise)
	{
		return NoiseRendered(new IntRect(0, 0, renderSize.x, renderSize.z), noise);
	}

	public static Texture2D NoiseRendered(IntRect rect, ModuleBase noise)
	{
		Texture2D texture2D = new Texture2D(rect.Width, rect.Height);
		foreach (IntVec2 square in rect.Squares)
		{
			texture2D.SetPixel(square.x, square.z, ColorForValue(noise.GetValue(square)));
		}
		texture2D.Apply();
		return texture2D;
	}

	private static Color ColorForValue(float val)
	{
		val = val * 0.5f + 0.5f;
		return ColorsFromSpectrum.Get(spectrum, val);
	}
}
