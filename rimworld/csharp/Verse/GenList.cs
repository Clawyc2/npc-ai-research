using System;
using System.Collections.Generic;

namespace Verse;

public static class GenList
{
	public static void Shuffle<T>(this IList<T> list)
	{
		int num = list.Count;
		while (num > 1)
		{
			num--;
			int index = Rand.RangeInclusive(0, num);
			T value = list[index];
			list[index] = list[num];
			list[num] = value;
		}
	}

	public static void InsertionSort<T>(this IList<T> list, Comparison<T> comparison)
	{
		int count = list.Count;
		for (int i = 1; i < count; i++)
		{
			T val = list[i];
			int num = i - 1;
			while (num >= 0 && comparison(list[num], val) > 0)
			{
				list[num + 1] = list[num];
				num--;
			}
			list[num + 1] = val;
		}
	}

	public static List<T> ListFullCopy<T>(this List<T> source)
	{
		List<T> list = new List<T>(source.Count);
		foreach (T item in source)
		{
			list.Add(item);
		}
		return list;
	}

	public static List<T> ListFullCopyOrNull<T>(this List<T> source)
	{
		return source?.ListFullCopy();
	}

	public static T RandomListElement<T>(this List<T> list)
	{
		if (list == null)
		{
			throw new InvalidOperationException("Getting random element from null list.");
		}
		if (list.Count == 0)
		{
			Log.Warning("Getting random element from empty list.");
			return default(T);
		}
		return list[Rand.Range(0, list.Count)];
	}
}
