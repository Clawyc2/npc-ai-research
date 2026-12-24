using UnityEngine;
using Verse;

namespace RimWorld;

public class WeatherManager : Saveable
{
	public const float TransitionTicks = 1000f;

	public WeatherEventHandler eventHandler = new WeatherEventHandler();

	public WeatherDef curWeather = WeatherDef.Named("Clear");

	public WeatherDef lastWeather = WeatherDef.Named("Clear");

	public int curWeatherAge;

	public float TransitionLerpFactor
	{
		get
		{
			float num = (float)curWeatherAge / 1000f;
			if (num > 1f)
			{
				num = 1f;
			}
			return num;
		}
	}

	public float RainRate => Mathf.Lerp(lastWeather.rainRate, curWeather.rainRate, TransitionLerpFactor);

	public float CurMoveTicksAddon => Mathf.Lerp(lastWeather.moveTicksAddonPct, curWeather.moveTicksAddonPct, TransitionLerpFactor);

	public float CurWindIntensity => Mathf.Lerp(lastWeather.windIntensity, curWeather.windIntensity, TransitionLerpFactor);

	public float CurWeatherAccuracyMultiplier => Mathf.Lerp(lastWeather.accuracyMultiplier, curWeather.accuracyMultiplier, TransitionLerpFactor);

	public void ExposeData()
	{
		Scribe_Defs.LookDef(ref curWeather, "curWeather");
		Scribe_Defs.LookDef(ref lastWeather, "lastWeather");
		Scribe_Values.LookValue(ref curWeatherAge, "curWeatherAge", 0, forceSave: true);
		if (Scribe.mode != LoadSaveMode.PostLoadInit)
		{
			return;
		}
		foreach (WeatherDef allDef in DefDatabase<WeatherDef>.AllDefs)
		{
			allDef.Worker.RecreateSustainers();
		}
	}

	public void TransitionTo(WeatherDef newWeather)
	{
		lastWeather = curWeather;
		curWeather = newWeather;
		curWeatherAge = 0;
	}

	public void DoWeatherGUI(Rect rect)
	{
		Text.Alignment = TextAnchor.MiddleRight;
		Rect rect2 = new Rect(rect);
		rect2.width -= 15f;
		Text.Font = GameFont.Small;
		Widgets.Label(rect2, curWeather.label);
		if (!curWeather.description.NullOrEmpty())
		{
			TooltipHandler.TipRegion(rect, curWeather.description);
		}
		Text.Alignment = TextAnchor.UpperLeft;
	}

	public void WeatherManagerTick()
	{
		eventHandler.WeatherEventHandlerTick();
		curWeatherAge++;
		curWeather.Worker.WeatherTick(TransitionLerpFactor);
		lastWeather.Worker.WeatherTick(1f - TransitionLerpFactor);
	}

	public void DrawAllWeather()
	{
		eventHandler.WeatherEventsDraw();
		lastWeather.Worker.DrawWeather();
		curWeather.Worker.DrawWeather();
	}
}
