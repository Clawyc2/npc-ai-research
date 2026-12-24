using System;
using System.Collections.Generic;

namespace Verse;

public static class ITabManager
{
	private static Dictionary<Type, ITab> sharedInstances = new Dictionary<Type, ITab>();

	public static ITab GetSharedInstance(Type tabType)
	{
		if (sharedInstances.TryGetValue(tabType, out var value))
		{
			return value;
		}
		value = (ITab)Activator.CreateInstance(tabType);
		sharedInstances.Add(tabType, value);
		return value;
	}
}
