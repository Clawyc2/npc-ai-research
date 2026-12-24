using System;
using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public static class Rand
{
	private static Stack<int> seedStack = new Stack<int>();

	public static float Value => UnityEngine.Random.value;

	public static int Seed
	{
		get
		{
			return UnityEngine.Random.seed;
		}
		set
		{
			UnityEngine.Random.seed = value;
		}
	}

	public static void RandomizeSeedFromTime()
	{
		Seed = DateTime.Now.GetHashCode();
	}

	public static int Range(int min, int max)
	{
		return UnityEngine.Random.Range(min, max);
	}

	public static int RangeInclusive(int min, int max)
	{
		return UnityEngine.Random.Range(min, max + 1);
	}

	public static float Range(float min, float max)
	{
		return UnityEngine.Random.Range(min, max);
	}

	public static void PushSeed()
	{
		seedStack.Push(Seed);
	}

	public static void PopSeed()
	{
		Seed = seedStack.Pop();
	}
}
