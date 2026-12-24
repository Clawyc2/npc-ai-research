using UnityEngine;

namespace VerseBase;

public static class MaterialMaker
{
	public static Material NewSolidColorMaterial(Color col)
	{
		return NewSolidColorMaterial(col, MatBases.SolidColor);
	}

	public static Material NewSolidColorMaterial(Color col, Material matBase)
	{
		Material material = new Material(matBase);
		material.color = col;
		return material;
	}

	public static Texture2D NewSolidColorTexture(float r, float g, float b, float a)
	{
		return NewSolidColorTexture(new Color(r, g, b, a));
	}

	public static Texture2D NewSolidColorTexture(Color color)
	{
		Texture2D texture2D = new Texture2D(1, 1);
		texture2D.SetPixel(0, 0, color);
		texture2D.Apply();
		return texture2D;
	}
}
