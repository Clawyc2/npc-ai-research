using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld;

public class HistoryAutoRecorderGroup : Saveable
{
	public HistoryAutoRecorderGroupDef def;

	public List<HistoryAutoRecorder> recorders;

	private List<SimpleCurveDrawInfo> curves;

	private int cachedGraphTickCount = -1;

	public HistoryAutoRecorderGroup()
	{
		recorders = new List<HistoryAutoRecorder>();
		curves = new List<SimpleCurveDrawInfo>();
	}

	public void CreateRecorders()
	{
		foreach (string historyAutoRecorderDef2 in def.historyAutoRecorderDefs)
		{
			HistoryAutoRecorderDef historyAutoRecorderDef = HistoryAutoRecorderDef.Named(historyAutoRecorderDef2);
			if (historyAutoRecorderDef != null)
			{
				HistoryAutoRecorder historyAutoRecorder = new HistoryAutoRecorder();
				historyAutoRecorder.def = historyAutoRecorderDef;
				recorders.Add(historyAutoRecorder);
			}
		}
	}

	public float GetMaxDay()
	{
		float num = 0f;
		foreach (HistoryAutoRecorder recorder in recorders)
		{
			int count = recorder.records.Count;
			if (count != 0)
			{
				float num2 = (float)((count - 1) * recorder.def.recordTicksFrequency) / 20000f;
				if (num2 > num)
				{
					num = num2;
				}
			}
		}
		return num;
	}

	public void Tick()
	{
		for (int i = 0; i < recorders.Count; i++)
		{
			recorders[i].Tick();
		}
	}

	public void DrawGraph(Rect rect, Rect legendRect, Vector2 section, SimpleCurveDrawerStyle curveDrawerStyle, List<CurveMark> marks)
	{
		int tickCount = Find.TickManager.tickCount;
		if (tickCount != cachedGraphTickCount)
		{
			cachedGraphTickCount = tickCount;
			curves.Clear();
			foreach (HistoryAutoRecorder recorder in recorders)
			{
				SimpleCurveDrawInfo simpleCurveDrawInfo = new SimpleCurveDrawInfo();
				simpleCurveDrawInfo.color = recorder.def.graphColor;
				simpleCurveDrawInfo.label = recorder.def.label;
				simpleCurveDrawInfo.curve = new SimpleCurve();
				for (int i = 0; i < recorder.records.Count; i++)
				{
					simpleCurveDrawInfo.curve.AddPoint(new CurvePoint((float)i * (float)recorder.def.recordTicksFrequency / 20000f, recorder.records[i]));
				}
				if (recorder.records.Count == 1)
				{
					simpleCurveDrawInfo.curve.AddPoint(new CurvePoint(5E-05f, recorder.records[0]));
				}
				curves.Add(simpleCurveDrawInfo);
			}
		}
		if (Mathf.Approximately(section.x, section.y))
		{
			section.y += 5E-05f;
		}
		curveDrawerStyle.FixedSection = section;
		curveDrawerStyle.LabelY = def.graphLabelY;
		curveDrawerStyle.UseFixedScale = def.useFixedScale;
		curveDrawerStyle.FixedScale = def.fixedScale;
		SimpleCurveDrawer.DrawCurves(curves, new Rect(rect.xMin, rect.yMin, rect.width, rect.height), curveDrawerStyle, marks, legendRect);
		Text.Alignment = TextAnchor.UpperLeft;
	}

	public void ExposeData()
	{
		Scribe_Defs.LookDef(ref def, "def");
		Scribe_Collections.LookList(ref recorders, "recorders", LookMode.Deep);
	}
}
