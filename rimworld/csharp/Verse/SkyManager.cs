using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using VerseBase;

namespace Verse;

public static class SkyManager
{
	public const float NightLength = 0.12f;

	private const float ShadowMaxLengthDay = 15f;

	private const float ShadowMaxLengthNight = 6f;

	public static float curSkyGlowPercent;

	private static readonly Color FogOfWarBaseColor = new Color32(63, 51, 46, byte.MaxValue);

	public static void UpdateSkylight()
	{
		SkyTarget skyTarget = CurrentWeatherSkytarget();
		float curDayNightCyclePercent = GenDate.CurDayNightCyclePercent;
		if (skyTarget.overrideShadowVector)
		{
			SetSunShadowVector(skyTarget.shadowVector);
		}
		else
		{
			float num;
			float y;
			if (curDayNightCyclePercent < 0.88f && curDayNightCyclePercent > 0.12f)
			{
				num = Mathf.Lerp(15f, -15f, curDayNightCyclePercent);
				y = -1.5f - 2.5f * (num * num / 100f);
			}
			else
			{
				float t = ((!(curDayNightCyclePercent > 0.88f)) ? (0.5f + curDayNightCyclePercent / 0.12f * 0.5f) : ((curDayNightCyclePercent - 0.88f) / 0.12f * 0.5f));
				num = Mathf.Lerp(6f, -6f, t);
				y = -0.9f - 2.5f * (num * num / 100f);
			}
			SetSunShadowVector(new Vector2(num, y));
		}
		curSkyGlowPercent = skyTarget.glowPercent;
		MatBases.LightOverlay.color = skyTarget.colors.sky;
		Color sky = skyTarget.colors.sky;
		sky.a = 1f;
		sky *= FogOfWarBaseColor;
		MatBases.FogOfWar.color = sky;
		MatBases.SunShadow.color = skyTarget.colors.shadow;
		Find.CameraColor.saturation = skyTarget.saturation;
		Color overlay = skyTarget.colors.overlay;
		WeatherDef lastWeather = Find.WeatherManager.lastWeather;
		WeatherDef curWeather = Find.WeatherManager.curWeather;
		IEnumerable<WeatherOverlay> enumerable = lastWeather.Worker.overlays.Concat(curWeather.Worker.overlays).Distinct();
		foreach (WeatherOverlay item in enumerable)
		{
			float a = 0.5f;
			if (lastWeather.Worker.overlays.Contains(item) && curWeather.Worker.overlays.Contains(item))
			{
				a = 1f;
			}
			else if (curWeather.Worker.overlays.Contains(item))
			{
				a = Find.WeatherManager.TransitionLerpFactor;
			}
			else if (lastWeather.Worker.overlays.Contains(item))
			{
				a = 1f - Find.WeatherManager.TransitionLerpFactor;
			}
			item.OverlayColor = new Color(overlay.r, overlay.g, overlay.b, a);
		}
	}

	public static void SetSunShadowVector(Vector2 vec)
	{
		Vector4 vector = new Vector4(vec.x, 0f, vec.y, 0f);
		MatBases.SunShadow.SetVector("_CastVect", vector);
	}

	private static SkyTarget CurrentWeatherSkytarget()
	{
		SkyTarget b = LerpedSkyTargetFrom(Find.WeatherManager.curWeather, GenDate.CurDayNightCyclePercent);
		SkyTarget a = LerpedSkyTargetFrom(Find.WeatherManager.lastWeather, GenDate.CurDayNightCyclePercent);
		SkyTarget skyTarget = SkyTarget.Lerp(a, b, Find.WeatherManager.TransitionLerpFactor);
		if (Find.MapConditionManager.WeatherLerpFactor > 0f)
		{
			skyTarget = SkyTarget.Lerp(skyTarget, Find.MapConditionManager.WeatherLerpTarget, Find.MapConditionManager.WeatherLerpFactor);
		}
		WeatherEvent overridingWeatherEvent = Find.WeatherManager.eventHandler.OverridingWeatherEvent;
		if (overridingWeatherEvent != null)
		{
			skyTarget = SkyTarget.Lerp(skyTarget, overridingWeatherEvent.OverrideSkyTarget, overridingWeatherEvent.OverrideSkyTargetLerpFactor);
		}
		return skyTarget;
	}

	private static SkyTarget LerpedSkyTargetFrom(WeatherDef curWeather, float curDayPercent)
	{
		List<SkyTarget> skyTargets = curWeather.skyTargets;
		SkyTarget skyTarget = skyTargets.Where((SkyTarget t) => t.dayPercent < curDayPercent).LastOrDefault();
		if (skyTarget == null)
		{
			skyTarget = skyTargets[0];
		}
		SkyTarget skyTarget2 = skyTargets.Where((SkyTarget t) => t.dayPercent >= curDayPercent).FirstOrDefault();
		if (skyTarget2 == null)
		{
			skyTarget2 = skyTargets[0];
		}
		float factor = (curDayPercent - skyTarget.dayPercent) / (skyTarget2.dayPercent - skyTarget.dayPercent);
		return SkyTarget.Lerp(skyTarget, skyTarget2, factor);
	}
}
