using System;
using System.Collections.Generic;
using RimWorld;

namespace Verse;

public class WeatherDef : Def
{
	public IntRange durationRange = new IntRange(8000, 40000);

	public bool repeatable;

	public Favorability favorability = Favorability.Neutral;

	public SimpleCurve commonalityRainfallFactor;

	public float rainRate;

	public float accuracyMultiplier = 1f;

	public float windIntensity = 1f;

	public float moveTicksAddonPct;

	public List<string> ambientSoundNames = new List<string>();

	public List<WeatherEventMaker> eventMakers = new List<WeatherEventMaker>();

	public List<Type> overlayClasses = new List<Type>();

	private float screenSaturation = 1f;

	private SkyColorSet skyColorsNightMid;

	private SkyColorSet skyColorsNightEdge;

	private SkyColorSet skyColorsDay;

	private SkyColorSet skyColorsDusk;

	[Unsaved]
	private WeatherWorker workerInt;

	[Unsaved]
	public List<SkyTarget> skyTargets = new List<SkyTarget>();

	public WeatherWorker Worker
	{
		get
		{
			if (workerInt == null)
			{
				workerInt = new WeatherWorker(this);
			}
			return workerInt;
		}
	}

	public override void PostLoad()
	{
		base.PostLoad();
		SetupSkyTargets();
		workerInt = new WeatherWorker(this);
	}

	protected void SetupSkyTargets()
	{
		float num = 0.12f;
		skyTargets.Add(new SkyTarget(0f, 0f, skyColorsNightMid));
		skyTargets.Add(new SkyTarget(0.06f, 0f, skyColorsNightMid));
		skyTargets.Add(new SkyTarget(num, 0f, skyColorsNightEdge));
		skyTargets.Add(new SkyTarget(0.2f, 0.5f, skyColorsDusk));
		skyTargets.Add(new SkyTarget(0.3f, 1f, skyColorsDay));
		skyTargets.Add(new SkyTarget(0.7f, 1f, skyColorsDay));
		skyTargets.Add(new SkyTarget(0.8f, 0.5f, skyColorsDusk));
		skyTargets.Add(new SkyTarget(1f - num, 0f, skyColorsNightEdge));
		skyTargets.Add(new SkyTarget(0.94f, 0f, skyColorsNightMid));
		foreach (SkyTarget skyTarget in skyTargets)
		{
			skyTarget.colors.sky.a = skyTarget.glowPercent;
			skyTarget.saturation = screenSaturation;
		}
	}

	public static WeatherDef Named(string defName)
	{
		return DefDatabase<WeatherDef>.GetNamed(defName);
	}
}
