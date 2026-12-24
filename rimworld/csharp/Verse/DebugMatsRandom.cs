using UnityEngine;
using VerseBase;

namespace Verse;

public static class DebugMatsRandom
{
	public const int MaterialCount = 100;

	private const float Opacity = 0.25f;

	private static readonly Material[] mats;

	static DebugMatsRandom()
	{
		mats = new Material[100];
		for (int i = 0; i < 100; i++)
		{
			mats[i] = MaterialMaker.NewSolidColorMaterial(new Color(Rand.Value, Rand.Value, Rand.Value, 0.25f));
		}
	}

	public static Material Mat(int ind)
	{
		ind %= 100;
		if (ind < 0)
		{
			ind *= -1;
		}
		return mats[ind];
	}
}
