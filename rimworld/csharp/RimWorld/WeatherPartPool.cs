using System;
using System.Collections.Generic;
using Verse;

namespace RimWorld;

public static class WeatherPartPool
{
	private static List<WeatherOverlay> instances = new List<WeatherOverlay>();

	public static WeatherOverlay GetInstanceOf<T>() where T : WeatherOverlay
	{
		foreach (WeatherOverlay instance in instances)
		{
			if (instance is T result)
			{
				return result;
			}
		}
		WeatherOverlay weatherOverlay = Activator.CreateInstance<T>();
		instances.Add(weatherOverlay);
		return weatherOverlay;
	}
}
