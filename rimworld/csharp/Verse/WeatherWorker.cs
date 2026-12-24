using System;
using System.Collections.Generic;
using RimWorld;
using Verse.Sound;

namespace Verse;

public class WeatherWorker
{
	private WeatherDef def;

	private List<Sustainer> ambienceSustainers;

	public List<WeatherOverlay> overlays = new List<WeatherOverlay>();

	public WeatherWorker(WeatherDef def)
	{
		this.def = def;
		foreach (Type overlayClass in def.overlayClasses)
		{
			WeatherOverlay item = (WeatherOverlay)GenGeneric.InvokeStaticGenericMethod(typeof(WeatherPartPool), overlayClass, "GetInstanceOf");
			overlays.Add(item);
		}
	}

	public void DrawWeather()
	{
		for (int i = 0; i < overlays.Count; i++)
		{
			overlays[i].DrawWeatherOverlay();
		}
	}

	public void RecreateSustainers()
	{
		ambienceSustainers = null;
	}

	public void WeatherTick(float lerpFactor)
	{
		if (def.ambientSoundNames.Count > 0)
		{
			if (ambienceSustainers == null || ambienceSustainers[0].Ended)
			{
				ambienceSustainers = new List<Sustainer>();
				for (int i = 0; i < def.ambientSoundNames.Count; i++)
				{
					SoundInfo info = SoundInfo.OnCamera(MaintenanceType.PerTick);
					info.SetParameter("LerpFactor", lerpFactor);
					Sustainer sustainer = SoundDef.Named(def.ambientSoundNames[i]).TrySpawnSustainer(info);
					if (sustainer != null)
					{
						ambienceSustainers.Add(sustainer);
					}
				}
			}
			else
			{
				for (int j = 0; j < ambienceSustainers.Count; j++)
				{
					ambienceSustainers[j].Maintain();
					ambienceSustainers[j].externalParams["LerpFactor"] = lerpFactor;
				}
			}
		}
		for (int k = 0; k < overlays.Count; k++)
		{
			overlays[k].WeatherOverlayTick();
		}
		for (int l = 0; l < def.eventMakers.Count; l++)
		{
			def.eventMakers[l].WeatherEventMakerTick(lerpFactor);
		}
	}
}
