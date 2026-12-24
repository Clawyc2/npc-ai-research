using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public class WeatherDecider : Saveable
{
	private const float RainChanceWithLargeFire = 0.75f;

	private int curWeatherDuration = 10000;

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref curWeatherDuration, "curWeatherDuration", 0, forceSave: true);
	}

	public void WeatherDeciderTick()
	{
		int num = curWeatherDuration;
		if (Find.StoryWatcher.watcherFire.LargeFireDangerPresent)
		{
			num = (int)((float)num * 0.25f);
		}
		if (Find.WeatherManager.curWeatherAge > num)
		{
			StartNextWeather();
		}
	}

	private void StartNextWeather()
	{
		WeatherDef weatherDef = NextWeather();
		Find.WeatherManager.TransitionTo(weatherDef);
		curWeatherDuration = weatherDef.durationRange.RandomInRange;
	}

	protected virtual WeatherDef NextWeather()
	{
		List<WeatherDef> list = DefDatabase<WeatherDef>.AllDefs.ToList();
		if (!Find.WeatherManager.curWeather.repeatable)
		{
			list.RemoveAll((WeatherDef we) => we == Find.WeatherManager.curWeather);
		}
		if (GenDate.DaysPassed < 5)
		{
			list.RemoveAll((WeatherDef we) => we.favorability < Favorability.Neutral);
		}
		if (Find.StoryWatcher.watcherFire.LargeFireDangerPresent && Rand.Value < 0.75f)
		{
			list.RemoveAll((WeatherDef we) => we.rainRate < 0.001f);
		}
		return list.RandomElementByWeight((WeatherDef w) => CurrentWeatherCommonality(w));
	}

	private float CurrentWeatherCommonality(WeatherDef weather)
	{
		BiomeDef biome = Find.Map.Biome;
		for (int i = 0; i < biome.baseWeatherCommonalities.Count; i++)
		{
			WeatherCommonalityRecord weatherCommonalityRecord = biome.baseWeatherCommonalities[i];
			if (weatherCommonalityRecord.weather == weather)
			{
				float num = weatherCommonalityRecord.commonality;
				if (weatherCommonalityRecord.weather.commonalityRainfallFactor != null)
				{
					num *= weatherCommonalityRecord.weather.commonalityRainfallFactor.Evaluate(Find.Map.WorldSquare.rainfall);
				}
				return num;
			}
		}
		return 0f;
	}
}
