using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld;

public class MapConditionManager : Saveable
{
	private List<MapCondition> activeConditions = new List<MapCondition>();

	private SkyColorSet EclipseSkyColorSet = new SkyColorSet(new Color(0.482f, 0.603f, 0.682f), new Color(1f, 1f, 1f), new Color(0.6f, 0.6f, 0.6f));

	public float WeatherLerpFactor
	{
		get
		{
			if (ActiveConditionOfDef(MapConditionDefOf.Eclipse) is MapCondition_Eclipse mapCondition_Eclipse)
			{
				return mapCondition_Eclipse.SkyLerpStrength;
			}
			return 0f;
		}
	}

	public SkyTarget WeatherLerpTarget => new SkyTarget(0f, 0f, EclipseSkyColorSet);

	public void RegisterCondition(MapCondition cond)
	{
		activeConditions.Add(cond);
	}

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref activeConditions, "activeConditions", LookMode.Deep);
	}

	public void MapConditionManagerTick()
	{
		for (int i = 0; i < activeConditions.Count; i++)
		{
			activeConditions[i].MapConditionTick();
		}
		activeConditions.RemoveAll((MapCondition cond) => cond.Expired);
	}

	public bool ConditionIsActive(MapConditionDef def)
	{
		return ActiveConditionOfDef(def) != null;
	}

	public MapCondition ActiveConditionOfDef(MapConditionDef def)
	{
		for (int i = 0; i < activeConditions.Count; i++)
		{
			if (def == activeConditions[i].def)
			{
				return activeConditions[i];
			}
		}
		return null;
	}

	public float TotalHeightAt(float width)
	{
		float num = 0f;
		for (int i = 0; i < activeConditions.Count; i++)
		{
			num += activeConditions[i].HeightAt(width);
		}
		return num;
	}

	public void DoConditionsUI(Rect rect)
	{
		GUI.BeginGroup(rect);
		float num = 0f;
		for (int i = 0; i < activeConditions.Count; i++)
		{
			float width = rect.width - 15f;
			Rect rect2 = new Rect(0f, num, width, activeConditions[i].HeightAt(width));
			Text.Font = GameFont.Small;
			Text.Alignment = TextAnchor.MiddleRight;
			Widgets.Label(rect2, activeConditions[i].Label);
			MapConditionDef localCondDef = activeConditions[i].def;
			TooltipHandler.TipRegion(tip: new TipSignal(() => localCondDef.label + "\n\n" + localCondDef.description, i * 631), rect: rect2);
			num += rect2.height;
		}
		GUI.EndGroup();
		Text.Alignment = TextAnchor.UpperLeft;
	}
}
