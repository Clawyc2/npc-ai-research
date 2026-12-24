using System;
using UnityEngine;
using Verse;

namespace RimWorld;

public static class GenTime
{
	public static float DayPassedPercent => (float)(Find.TickManager.tickCount % 20000) / 20000f;

	public static string DayPassedPercentString => (100f * DayPassedPercent).ToString("##0") + "%";

	public static int HourInt => Mathf.FloorToInt(DayPassedPercent * 24f);

	public static float HourFloat => DayPassedPercent * 24f;

	public static float TicksToSeconds(this int numTicks)
	{
		return (float)numTicks / 60f;
	}

	public static int SecondsToTicks(this float numSeconds)
	{
		return (int)Math.Round(60f * numSeconds);
	}

	public static string TickstoSecondsString(this int numTicks)
	{
		return numTicks.TicksToSeconds().ToString("F1") + " " + "SecondsLower".Translate();
	}

	public static string SecondsToTicksString(this float numSeconds)
	{
		return numSeconds.SecondsToTicks().ToString();
	}

	public static float TicksToDays(this int numTicks)
	{
		return (float)numTicks / 20000f;
	}

	public static string TickstoDaysString(this int numTicks)
	{
		return numTicks.TicksToDays().ToString("F1") + " " + "DaysLower".Translate();
	}
}
