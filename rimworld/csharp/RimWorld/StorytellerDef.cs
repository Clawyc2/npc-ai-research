using System;
using UnityEngine;
using Verse;

namespace RimWorld;

public class StorytellerDef : Def
{
	public string quotation = "No quotation.";

	public int listOrder = 9999;

	public Texture2D portraitLarge;

	public Texture2D portraitTiny;

	public Type incidentMakerClass;

	public int threatCycleLength = 14;

	public int minIntervalBigThreats = 50000;

	public float classic_RandomEventChance = 0.17f;

	public float classic_BigThreatChance = 0.4f;

	public float classic_SmallThreatChance = 0.02f;

	public float random_AverageIncidentsPerDay = 0.9f;

	public float random_NoThreatWeight = 0.8f;

	public float random_SmallThreatWeight = 0.1f;

	public float random_LargeThreatWeight = 0.1f;

	public int friendly_MinTicksBetweenBigThreats = 260000;

	public float friendly_BigThreatChance = 0.05f;

	public float friendly_UnfavorableEventSkipChance = 0.8f;

	public float desiredPopulationMin = 3f;

	public float desiredPopulationMax = 10f;

	public float desiredPopulationCritical = 13f;

	public int desiredPopulationGainInterval = 70000;

	public int random_MaxBigThreatIntervalDays = 22;
}
