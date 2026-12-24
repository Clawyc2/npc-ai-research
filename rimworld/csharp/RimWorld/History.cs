using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld;

public class History : Saveable
{
	private List<HistoryAutoRecorderGroup> autoRecorderGroups;

	private SimpleCurveDrawerStyle curveDrawerStyle;

	private List<GameEvent> gameEvents;

	public History()
	{
		autoRecorderGroups = new List<HistoryAutoRecorderGroup>();
		foreach (HistoryAutoRecorderGroupDef allDef in DefDatabase<HistoryAutoRecorderGroupDef>.AllDefs)
		{
			HistoryAutoRecorderGroup historyAutoRecorderGroup = new HistoryAutoRecorderGroup();
			historyAutoRecorderGroup.def = allDef;
			historyAutoRecorderGroup.CreateRecorders();
			autoRecorderGroups.Add(historyAutoRecorderGroup);
		}
		curveDrawerStyle = new SimpleCurveDrawerStyle();
		curveDrawerStyle.DrawMeasure = true;
		curveDrawerStyle.DrawPoints = false;
		curveDrawerStyle.DrawBackground = true;
		curveDrawerStyle.DrawBackgroundLines = false;
		curveDrawerStyle.DrawLegend = true;
		curveDrawerStyle.DrawCurveMousePoint = true;
		curveDrawerStyle.OnlyPositiveValues = true;
		curveDrawerStyle.UseFixedSection = true;
		curveDrawerStyle.UseAntiAliasedLines = true;
		curveDrawerStyle.PointsRemoveOptimization = true;
		curveDrawerStyle.MeasureLabelsXCount = 10;
		curveDrawerStyle.MeasureLabelsYCount = 5;
		curveDrawerStyle.LabelX = "Day".Translate();
		curveDrawerStyle.LabelY = "Value".Translate();
		gameEvents = new List<GameEvent>();
	}

	public void HistoryTick()
	{
		for (int i = 0; i < autoRecorderGroups.Count; i++)
		{
			autoRecorderGroups[i].Tick();
		}
		HistoryUpload.Tick();
	}

	public GameEvent AddGameEvent(string text, GameEventType type, bool sendLetter, TargetPack letterLookTarget, string debugText = "")
	{
		GameEvent gameEvent = new GameEvent(Find.TickManager.tickCount, text, type, debugText);
		AddGameEvent(gameEvent, sendLetter, letterLookTarget);
		return gameEvent;
	}

	public GameEvent AddGameEvent(string text, GameEventType type, bool sendLetter, string debugText = "")
	{
		GameEvent gameEvent = new GameEvent(Find.TickManager.tickCount, text, type, debugText);
		AddGameEvent(gameEvent, sendLetter, TargetPack.Invalid);
		return gameEvent;
	}

	public void AddGameEvent(GameEvent newEvent, bool sendLetter, TargetPack letterLookTarget)
	{
		gameEvents.Add(newEvent);
		if (sendLetter)
		{
			Letter let = new Letter(gameEvents.Count - 1, letterLookTarget);
			Find.LetterStack.ReceiveLetter(let);
		}
	}

	public GameEvent GetGameEvent(int index)
	{
		if (index >= 0 && index < gameEvents.Count)
		{
			return gameEvents[index];
		}
		return null;
	}

	public float GetMaxGameEventsDay()
	{
		float num = 0f;
		foreach (GameEvent gameEvent in gameEvents)
		{
			float num2 = (float)gameEvent.ticks / 20000f;
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}

	public IEnumerable<HistoryAutoRecorderGroup> Groups()
	{
		foreach (HistoryAutoRecorderGroup autoRecorderGroup in autoRecorderGroups)
		{
			yield return autoRecorderGroup;
		}
	}

	public void DrawGraph(HistoryAutoRecorderGroup group, Rect rect, Rect legendRect, Vector2 section)
	{
		float yMin = rect.yMin;
		Text.Font = GameFont.Medium;
		Text.Alignment = TextAnchor.UpperCenter;
		Widgets.Label(new Rect(rect.xMin, yMin, rect.width, 30f), new GUIContent(group.def.label));
		yMin += 50f;
		Text.Font = GameFont.Small;
		List<CurveMark> list = new List<CurveMark>();
		foreach (GameEvent gameEvent in gameEvents)
		{
			float x = (float)gameEvent.ticks / 20000f;
			list.Add(new CurveMark(x, gameEvent.FullText, gameEvent.type.GetColor()));
		}
		rect.yMin += yMin;
		rect.height -= yMin;
		group.DrawGraph(rect, legendRect, section, curveDrawerStyle, list);
	}

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref autoRecorderGroups, "autoRecorderGroups", LookMode.Deep);
		Scribe_Collections.LookList(ref gameEvents, "gameEvents", LookMode.Deep);
	}
}
