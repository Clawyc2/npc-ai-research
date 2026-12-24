using System;
using Verse;

namespace RimWorld;

public class IncidentDef : Def
{
	public Type workerClass;

	public float chance;

	public Favorability favorability = Favorability.Neutral;

	public IncidentThreatLevel threatLevel;

	public IncidentPopulationEffect populationEffect = IncidentPopulationEffect.None;

	public int minRefireDays;

	public bool pointsScaleable;

	public float minThreatPoints = -1f;

	[Unsaved]
	private IncidentWorker workerInt;

	public IncidentWorker Worker
	{
		get
		{
			if (workerInt == null)
			{
				workerInt = (IncidentWorker)Activator.CreateInstance(workerClass);
			}
			return workerInt;
		}
	}

	public static IncidentDef Named(string defName)
	{
		return DefDatabase<IncidentDef>.GetNamed(defName);
	}
}
