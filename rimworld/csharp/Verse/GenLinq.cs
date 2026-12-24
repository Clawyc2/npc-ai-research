using System;
using System.Collections.Generic;
using System.Linq;

namespace Verse;

public static class GenLinq
{
	public static bool SharesElementWith<T>(this IEnumerable<T> source, IEnumerable<T> other)
	{
		return source.Any((T item) => other.Contains(item));
	}

	public static IEnumerable<T> InRandomOrder<T>(this IEnumerable<T> source)
	{
		List<T> list = source.ToList();
		int countUnChosen = list.Count;
		int rand2 = 0;
		while (countUnChosen > 0)
		{
			rand2 = Rand.Range(0, countUnChosen);
			yield return list[rand2];
			T temp = list[rand2];
			list[rand2] = list[countUnChosen - 1];
			list[countUnChosen - 1] = temp;
			countUnChosen--;
		}
	}

	public static T RandomElement<T>(this IEnumerable<T> source)
	{
		return source.ToList().RandomListElement();
	}

	public static T RandomElementByWeight<T>(this IEnumerable<T> source, Func<T, float> weightSelector)
	{
		float num = source.Sum(weightSelector);
		float num2 = Rand.Value * num;
		float num3 = 0f;
		foreach (T item in source)
		{
			num3 += weightSelector(item);
			if (num3 >= num2)
			{
				return item;
			}
		}
		return default(T);
	}

	public static bool TryRandomElement<T>(this IEnumerable<T> source, out T foundItem)
	{
		if (!source.Any())
		{
			foundItem = default(T);
			return false;
		}
		foundItem = source.RandomElement();
		return true;
	}

	public static T RandomEnumValue<T>()
	{
		return Enum.GetValues(typeof(T)).Cast<T>().ToList()
			.RandomListElement();
	}

	public static TSource MaxBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> selector)
	{
		return source.MaxBy(selector, Comparer<TKey>.Default);
	}

	public static TSource MaxBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> selector, IComparer<TKey> comparer)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (selector == null)
		{
			throw new ArgumentNullException("selector");
		}
		if (comparer == null)
		{
			throw new ArgumentNullException("comparer");
		}
		using IEnumerator<TSource> enumerator = source.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return default(TSource);
		}
		TSource val = enumerator.Current;
		TKey y = selector(val);
		while (enumerator.MoveNext())
		{
			TSource current = enumerator.Current;
			TKey val2 = selector(current);
			if (comparer.Compare(val2, y) > 0)
			{
				val = current;
				y = val2;
			}
		}
		return val;
	}

	public static TSource MinBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> selector)
	{
		return source.MinBy(selector, Comparer<TKey>.Default);
	}

	public static TSource MinBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> selector, IComparer<TKey> comparer)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (selector == null)
		{
			throw new ArgumentNullException("selector");
		}
		if (comparer == null)
		{
			throw new ArgumentNullException("comparer");
		}
		using IEnumerator<TSource> enumerator = source.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return default(TSource);
		}
		TSource val = enumerator.Current;
		TKey y = selector(val);
		while (enumerator.MoveNext())
		{
			TSource current = enumerator.Current;
			TKey val2 = selector(current);
			if (comparer.Compare(val2, y) < 0)
			{
				val = current;
				y = val2;
			}
		}
		return val;
	}
}
