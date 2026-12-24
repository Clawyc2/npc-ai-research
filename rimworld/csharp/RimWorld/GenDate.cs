using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld;

public static class GenDate
{
	public const int TicksPerDay = 20000;

	public const int DaysPerMonth = 15;

	public const int MonthsPerYear = 12;

	public const float SecondsPerTickAsFractionOfDay = 4f;

	public const float TickRaresPerDay = 0.0125f;

	public const int TicksPerMonth = 300000;

	public const int TicksPerYear = 3600000;

	private static readonly List<string> MonthNameKeysFull = new List<string>
	{
		"MonthFullJanuary", "MonthFullFebruary", "MonthFullMarch", "MonthFullApril", "MonthFullMay", "MonthFullJune", "MonthFullJuly", "MonthFullAugust", "MonthFullSeptember", "MonthFullOctober",
		"MonthFullNovember", "MonthFullDecember"
	};

	private static readonly List<string> MonthNameKeysShort = new List<string>
	{
		"MonthShortJanuary", "MonthShortFebruary", "MonthShortMarch", "MonthShortApril", "MonthShortMay", "MonthShortJune", "MonthShortJuly", "MonthShortAugust", "MonthShortSeptember", "MonthShortOctober",
		"MonthShortNovember", "MonthShortDecember"
	};

	private static int TickCount => Find.TickManager.tickCount;

	public static int DaysPassed => DaysPassedAt(TickCount);

	public static int MonthsPassed => MonthsPassedAt(TickCount);

	public static int YearsPassed => YearsPassedAt(TickCount);

	public static int MonthOfYear => MonthsPassed % 12;

	public static float CurDayNightCyclePercent => CurFullDayPercent;

	public static float CurFullDayPercent
	{
		get
		{
			int num = Find.TickManager.tickCount % 20000;
			if (num == 0)
			{
				num = 1;
			}
			return (float)num / 20000f;
		}
	}

	public static string DateShortStringCurrent => DateShortStringAt(TickCount);

	public static string MonthDateShortStringCurrent => MonthDateShortStringAt(TickCount);

	public static float GetSunVisibility(Vector3 posOnEarth)
	{
		posOnEarth.Normalize();
		Quaternion quaternion = default(Quaternion);
		quaternion.eulerAngles = new Vector3(0f, 360f * CurFullDayPercent, 0f);
		posOnEarth = quaternion * posOnEarth;
		quaternion.eulerAngles = new Vector3(0f, 0f, 23.4f);
		posOnEarth = quaternion * posOnEarth;
		Vector3 vector = new Vector3(10000f, 0f, 0f);
		quaternion.eulerAngles = new Vector3(0f, (float)(Find.TickManager.tickCount % 3600000) / 3600000f, 0f);
		vector = quaternion * vector;
		Vector3 rhs = vector + posOnEarth * 100f;
		rhs.Normalize();
		float num = 0f - Vector3.Dot(posOnEarth, rhs);
		if (num < 0f)
		{
			return 0f;
		}
		return num;
	}

	public static int DaysPassedAt(int ticks)
	{
		return Mathf.FloorToInt((float)ticks / 20000f);
	}

	public static int MonthsPassedAt(int ticks)
	{
		return Mathf.FloorToInt((float)ticks / 300000f);
	}

	public static int YearsPassedAt(int ticks)
	{
		return Mathf.FloorToInt((float)ticks / 3600000f);
	}

	public static int DaysPassedInMonthAt(int ticks)
	{
		return DaysPassedAt(ticks) % 15;
	}

	public static int MonthsPassedInYearAt(int ticks)
	{
		return MonthsPassedAt(ticks) % 12;
	}

	public static string MonthNameFullAt(int ticks)
	{
		return MonthNameKeysFull[MonthsPassedInYearAt(ticks)].Translate();
	}

	public static string MonthNameShortAt(int ticks)
	{
		return MonthNameKeysShort[MonthsPassedInYearAt(ticks)].Translate();
	}

	public static string DateShortStringAt(int ticks)
	{
		return "FullDate".Translate(MonthNameShortAt(ticks), DaysPassedInMonthAt(ticks) + 1, YearsPassedAt(ticks) + 1);
	}

	public static string MonthDateShortStringAt(int ticks)
	{
		return "MonthFullDate".Translate(MonthNameShortAt(ticks), DaysPassedInMonthAt(ticks) + 1);
	}

	public static void DatesTick()
	{
		if (Find.TickManager.tickCount % 20000 == 0)
		{
			DayEnded();
		}
	}

	private static void DayEnded()
	{
	}
}
