using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Verse;

public static class SimpleCurveDrawer
{
	private const float PointSize = 10f;

	private static readonly Texture2D PointTex = ContentFinder<Texture2D>.Get("UI/Widgets/Dev/CurvePoint");

	private static readonly Color AxisLineColor = new Color(0.2f, 0.5f, 1f, 1f);

	private static readonly Color MajorLineColor = new Color(0.2f, 0.4f, 1f, 0.6f);

	private static readonly Color MinorLineColor = new Color(0.2f, 0.3f, 1f, 0.19f);

	private static readonly float measurePadding = 40f;

	private static readonly float measureLineSize = 5f;

	private static readonly float legendCellWidth = 140f;

	private static readonly float legendCellHeight = 20f;

	public static void DrawCurve(SimpleCurve curve, Rect screenRect, SimpleCurveDrawerStyle style = null, List<CurveMark> marks = null, [Optional] Rect legendScreenRect)
	{
		SimpleCurveDrawInfo simpleCurveDrawInfo = new SimpleCurveDrawInfo();
		simpleCurveDrawInfo.curve = curve;
		DrawCurve(simpleCurveDrawInfo, screenRect, style, marks, legendScreenRect);
	}

	public static void DrawCurve(SimpleCurveDrawInfo curve, Rect screenRect, SimpleCurveDrawerStyle style = null, List<CurveMark> marks = null, [Optional] Rect legendScreenRect)
	{
		if (curve.curve != null)
		{
			List<SimpleCurveDrawInfo> list = new List<SimpleCurveDrawInfo>();
			list.Add(curve);
			DrawCurves(list, screenRect, style, marks, legendScreenRect);
		}
	}

	public static void DrawCurves(List<SimpleCurveDrawInfo> curves, Rect screenRect, SimpleCurveDrawerStyle style = null, List<CurveMark> marks = null, [Optional] Rect legendScreenRect)
	{
		if (style == null)
		{
			style = new SimpleCurveDrawerStyle();
		}
		if (curves.Count == 0)
		{
			return;
		}
		Rect rect = screenRect;
		if (style.DrawMeasure)
		{
			rect = screenRect.GetInnerRect(measurePadding / 2f);
			rect.x += measurePadding / 2f;
			rect.y -= measurePadding / 2f;
		}
		bool flag = true;
		Rect viewRect = default(Rect);
		foreach (SimpleCurveDrawInfo curf in curves)
		{
			if (curf.curve != null)
			{
				if (flag)
				{
					flag = false;
					viewRect = curf.curve.View.rect;
					continue;
				}
				viewRect.xMin = Mathf.Min(viewRect.xMin, curf.curve.View.rect.xMin);
				viewRect.xMax = Mathf.Max(viewRect.xMax, curf.curve.View.rect.xMax);
				viewRect.yMin = Mathf.Min(viewRect.yMin, curf.curve.View.rect.yMin);
				viewRect.yMax = Mathf.Max(viewRect.yMax, curf.curve.View.rect.yMax);
			}
		}
		if (style.UseFixedScale)
		{
			viewRect.yMin = style.FixedScale.x;
			viewRect.yMax = style.FixedScale.y;
		}
		if (style.OnlyPositiveValues)
		{
			if (viewRect.xMin < 0f)
			{
				viewRect.xMin = 0f;
			}
			if (viewRect.yMin < 0f)
			{
				viewRect.yMin = 0f;
			}
		}
		if (style.UseFixedSection)
		{
			viewRect.xMin = style.FixedSection.x;
			viewRect.xMax = style.FixedSection.y;
		}
		if (Mathf.Approximately(viewRect.width, 0f) || Mathf.Approximately(viewRect.height, 0f))
		{
			return;
		}
		if (style.DrawBackground)
		{
			GUI.color = new Color(0.302f, 0.318f, 0.365f);
			GUI.DrawTexture(rect, BaseContent.WhiteTex);
		}
		if (style.DrawBackgroundLines)
		{
			DrawGraphBackgroundLines(rect, viewRect);
		}
		if (style.DrawMeasure)
		{
			DrawCurveMeasure(viewRect, screenRect, rect, style.MeasureLabelsXCount, style.MeasureLabelsYCount);
		}
		foreach (SimpleCurveDrawInfo curf2 in curves)
		{
			DrawCurveLines(curf2, rect, style.DrawPoints, viewRect, style.UseAntiAliasedLines, style.PointsRemoveOptimization);
		}
		if (style.DrawLegend)
		{
			DrawCurvesLegend(legendScreenRect, curves);
		}
		if (style.DrawCurveMousePoint)
		{
			DrawCurveMousePoint(curves, rect, viewRect, style.LabelX, style.LabelY);
		}
		if (marks != null)
		{
			Rect screenRect2 = rect;
			screenRect2.yMin -= 15f;
			screenRect2.height = 15f;
			DrawCurveMarks(marks, screenRect2, viewRect);
		}
	}

	public static void DrawCurveLines(SimpleCurveDrawInfo curve, Rect screenRect, bool drawPoints, Rect viewRect, bool useAALines, bool pointsRemoveOptimization)
	{
		if (curve.curve == null || curve.curve.PointsCount == 0)
		{
			return;
		}
		Rect position = screenRect;
		position.yMin -= 1f;
		position.yMax += 1f;
		GUI.BeginGroup(position);
		if (Event.current.type == EventType.Repaint)
		{
			if (useAALines)
			{
				bool flag = true;
				Vector2 start = default(Vector2);
				Vector2 curvePoint = default(Vector2);
				int num = curve.curve.AllPoints.Count((CurvePoint x) => x.x >= viewRect.xMin && x.x <= viewRect.xMax);
				int num2 = RemovePointsOptimizationFreq(num);
				int num3 = 0;
				foreach (CurvePoint allPoint in curve.curve.AllPoints)
				{
					num3++;
					if (!pointsRemoveOptimization || num3 % num2 != 0 || num3 == num - 1)
					{
						curvePoint.x = allPoint.x;
						curvePoint.y = allPoint.y;
						Vector2 vector = CurveToScreenCoordsInsideScreenRect(curvePoint, screenRect, viewRect);
						if (flag)
						{
							flag = false;
						}
						else if ((start.x >= 0f && start.x <= screenRect.width) || (vector.x >= 0f && vector.x <= screenRect.width))
						{
							GenUI.DrawLine(start, vector, curve.color, 1f);
						}
						start = vector;
					}
				}
				Vector2 start2 = CurveToScreenCoordsInsideScreenRect(curve.curve.AllPoints.First(), screenRect, viewRect);
				Vector2 start3 = CurveToScreenCoordsInsideScreenRect(curve.curve.AllPoints.Last(), screenRect, viewRect);
				GenUI.DrawLine(start2, new Vector2(0f, start2.y), curve.color, 1f);
				GenUI.DrawLine(start3, new Vector2(screenRect.width, start3.y), curve.color, 1f);
			}
			else
			{
				GUI.color = curve.color;
				float num4 = viewRect.x;
				float num5 = screenRect.width / 1f;
				float num6 = viewRect.width / num5;
				while (num4 < viewRect.xMax)
				{
					num4 += num6;
					Vector2 vector2 = CurveToScreenCoordsInsideScreenRect(new Vector2(num4, curve.curve.Evaluate(num4)), screenRect, viewRect);
					GUI.DrawTexture(new Rect(vector2.x, vector2.y, 1f, 1f), BaseContent.WhiteTex);
				}
			}
			GUI.color = Color.white;
		}
		if (drawPoints)
		{
			foreach (CurvePoint allPoint2 in curve.curve.AllPoints)
			{
				Vector2 screenPoint = CurveToScreenCoordsInsideScreenRect(allPoint2.loc, screenRect, viewRect);
				DrawPoint(screenPoint);
			}
		}
		foreach (float debugInputValue in curve.curve.View.DebugInputValues)
		{
			float num7 = debugInputValue;
			GUI.color = new Color(0f, 1f, 0f, 0.25f);
			DrawInfiniteVerticalLine(num7, screenRect, viewRect);
			float y = curve.curve.Evaluate(num7);
			Vector2 curvePoint2 = new Vector2(num7, y);
			Vector2 screenPoint2 = CurveToScreenCoordsInsideScreenRect(curvePoint2, screenRect, viewRect);
			GUI.color = Color.green;
			DrawPoint(screenPoint2);
			GUI.color = Color.white;
		}
		GUI.EndGroup();
	}

	public static void DrawCurveMeasure(Rect viewRect, Rect screenRect, Rect graphRect, int xLabelsCount, int yLabelsCount)
	{
		Vector2 vector = new Vector2(viewRect.x, viewRect.y + viewRect.height);
		Vector2 vector2 = new Vector2(viewRect.x, viewRect.y);
		Vector2 vector3 = new Vector2(viewRect.x + viewRect.width, viewRect.y);
		Text.Font = GameFont.Small;
		Color color = new Color(0.45f, 0.45f, 0.45f);
		Color color2 = new Color(0.7f, 0.7f, 0.7f);
		GUI.BeginGroup(screenRect);
		Text.Alignment = TextAnchor.UpperCenter;
		string text = string.Empty;
		for (int i = 0; i < xLabelsCount; i++)
		{
			string text2 = ((vector3.x - vector2.x) / (float)xLabelsCount * (float)i + vector2.x).ToString("F0");
			if (!(text2 == text))
			{
				text = text2;
				float num = graphRect.width / (float)xLabelsCount * (float)i + measurePadding;
				float num2 = screenRect.height - measurePadding;
				GUI.color = color;
				GenUI.DrawLineVertical(new Vector2(num, num2), measureLineSize);
				GUI.color = color2;
				Widgets.Label(new Rect(num - 31f, num2 + 2f, 60f, 30f), new GUIContent(text2));
			}
		}
		text = string.Empty;
		Text.Alignment = TextAnchor.UpperRight;
		for (int j = 0; j < yLabelsCount; j++)
		{
			string text3 = ((vector.y - vector2.y) / (float)yLabelsCount * (float)j + vector2.y).ToString("F0");
			if (!(text3 == text))
			{
				text = text3;
				float num3 = measurePadding;
				float num4 = graphRect.height / (float)yLabelsCount * (float)(yLabelsCount - j);
				GUI.color = color;
				GenUI.DrawLineHorizontal(new Vector2(num3 - measureLineSize, num4), measureLineSize + graphRect.width);
				GUI.color = color2;
				Widgets.Label(new Rect(num3 - measurePadding, num4 - 10f, measurePadding - measureLineSize, 20f), new GUIContent(text3));
			}
		}
		GUI.EndGroup();
		GUI.color = new Color(1f, 1f, 1f);
		Text.Alignment = TextAnchor.UpperLeft;
	}

	public static void DrawCurvesLegend(Rect rect, List<SimpleCurveDrawInfo> curves)
	{
		Text.Alignment = TextAnchor.UpperLeft;
		Text.Font = GameFont.Small;
		GUI.BeginGroup(rect);
		float num = 0f;
		float num2 = 0f;
		int num3 = (int)(rect.width / legendCellWidth);
		int num4 = 0;
		foreach (SimpleCurveDrawInfo curf in curves)
		{
			GUI.color = curf.color;
			GUI.DrawTexture(new Rect(num, num2 + 2f, 15f, 15f), BaseContent.WhiteTex);
			GUI.color = Color.white;
			num += 20f;
			if (curf.label != null)
			{
				Widgets.Label(new Rect(num, num2, legendCellWidth, legendCellHeight), new GUIContent(curf.label));
			}
			num4++;
			if (num4 == num3)
			{
				num4 = 0;
				num = 0f;
				num2 += legendCellHeight;
			}
			else
			{
				num += legendCellWidth;
			}
		}
		GUI.EndGroup();
		GUI.color = Color.white;
	}

	public static void DrawCurveMousePoint(List<SimpleCurveDrawInfo> curves, Rect screenRect, Rect viewRect, string labelX, string labelY)
	{
		if (curves.Count == 0)
		{
			return;
		}
		Vector2 point = GUIUtility.ScreenToGUIPoint(GenUI.AbsMousePosition());
		if (!screenRect.Contains(point))
		{
			return;
		}
		GUI.BeginGroup(screenRect);
		point = GUIUtility.ScreenToGUIPoint(GenUI.AbsMousePosition());
		point.x += screenRect.x;
		Vector2 vector = default(Vector2);
		Vector2 vector2 = default(Vector2);
		bool flag = false;
		foreach (SimpleCurveDrawInfo curf in curves)
		{
			if (curf.curve.AllPoints.Any())
			{
				Vector2 vector3 = ScreenToCurveCoords(point, screenRect, viewRect);
				vector3.y = curf.curve.Evaluate(vector3.x);
				Vector2 vector4 = CurveToScreenCoordsInsideScreenRect(vector3, screenRect, viewRect);
				if (!flag || Vector2.Distance(vector4, point) < Vector2.Distance(vector2, point))
				{
					flag = true;
					vector = vector3;
					vector2 = vector4;
				}
			}
		}
		DrawPoint(vector2);
		Rect rect = new Rect(vector2.x, vector2.y, 100f, 60f);
		Text.Alignment = TextAnchor.UpperLeft;
		if (rect.x + rect.width > screenRect.width)
		{
			rect.x -= rect.width;
			Text.Alignment = TextAnchor.UpperRight;
		}
		if (rect.y + rect.height > screenRect.height)
		{
			rect.y -= rect.height;
			if (Text.Alignment == TextAnchor.UpperLeft)
			{
				Text.Alignment = TextAnchor.LowerLeft;
			}
			else
			{
				Text.Alignment = TextAnchor.LowerRight;
			}
		}
		Widgets.Label(rect, new GUIContent(labelX + ": " + vector.x.ToString("0.##") + "\n" + labelY + ": " + vector.y.ToString("0.##")));
		Text.Alignment = TextAnchor.UpperLeft;
		GUI.EndGroup();
	}

	public static void DrawCurveMarks(List<CurveMark> marks, Rect screenRect, Rect viewRect)
	{
		float x = viewRect.x;
		float num = viewRect.x + viewRect.width;
		float num2 = screenRect.y + 5f;
		float num3 = screenRect.yMax - 5f;
		int num4 = 0;
		foreach (CurveMark mark in marks)
		{
			if (mark.x >= x && mark.x <= num)
			{
				GUI.color = mark.color;
				Vector2 screenPoint = default(Vector2);
				screenPoint.x = screenRect.x + (mark.x - x) / (num - x) * screenRect.width;
				screenPoint.y = ((num4 % 2 != 0) ? num3 : num2);
				DrawPoint(screenPoint);
				TooltipHandler.TipRegion(new Rect(screenPoint.x - 5f, screenPoint.y - 5f, 10f, 10f), new TipSignal(mark.message));
			}
			num4++;
		}
		GUI.color = Color.white;
	}

	private static void DrawPoint(Vector2 screenPoint)
	{
		Rect position = new Rect(screenPoint.x - 5f, screenPoint.y - 5f, 10f, 10f);
		GUI.DrawTexture(position, PointTex);
	}

	private static void DrawInfiniteVerticalLine(float curveX, Rect screenRect, Rect viewRect)
	{
		GenUI.DrawLineVertical(new Vector2(CurveToScreenCoordsInsideScreenRect(new Vector2(curveX, 0f), screenRect, viewRect).x, -999f), 9999f);
	}

	private static void DrawInfiniteHorizontalLine(float curveY, Rect screenRect, Rect viewRect)
	{
		GenUI.DrawLineHorizontal(new Vector2(-999f, CurveToScreenCoordsInsideScreenRect(new Vector2(0f, curveY), screenRect, viewRect).y), 9999f);
	}

	public static Vector2 CurveToScreenCoordsInsideScreenRect(Vector2 curvePoint, Rect screenRect, Rect viewRect)
	{
		Vector2 result = curvePoint;
		result.x -= viewRect.x;
		result.y -= viewRect.y;
		result.x *= screenRect.width / viewRect.width;
		result.y *= screenRect.height / viewRect.height;
		result.y = screenRect.height - result.y;
		return result;
	}

	public static Vector2 ScreenToCurveCoords(Vector2 screenPoint, Rect screenRect, Rect viewRect)
	{
		Vector2 loc = screenPoint;
		loc.x -= screenRect.x;
		loc.y -= screenRect.y;
		loc.y = screenRect.height - loc.y;
		loc.x /= screenRect.width / viewRect.width;
		loc.y /= screenRect.height / viewRect.height;
		loc.x += viewRect.x;
		loc.y += viewRect.y;
		return new CurvePoint(loc);
	}

	public static void DrawGraphBackgroundLines(Rect screenRect, Rect viewRect)
	{
		GUI.BeginGroup(screenRect);
		float num = 0.01f;
		while (viewRect.width / (num * 10f) > 4f)
		{
			num *= 10f;
		}
		for (float num2 = (float)Mathf.FloorToInt(viewRect.x / num) * num; num2 < viewRect.xMax; num2 += num)
		{
			if (Mathf.Abs(num2 % (10f * num)) < 0.001f)
			{
				GUI.color = MajorLineColor;
			}
			else
			{
				GUI.color = MinorLineColor;
			}
			DrawInfiniteVerticalLine(num2, screenRect, viewRect);
		}
		float num3 = 0.01f;
		while (viewRect.height / (num3 * 10f) > 4f)
		{
			num3 *= 10f;
		}
		for (float num4 = (float)Mathf.FloorToInt(viewRect.y / num3) * num3; num4 < viewRect.yMax; num4 += num3)
		{
			if (Mathf.Abs(num4 % (10f * num3)) < 0.001f)
			{
				GUI.color = MajorLineColor;
			}
			else
			{
				GUI.color = MinorLineColor;
			}
			DrawInfiniteHorizontalLine(num4, screenRect, viewRect);
		}
		GUI.color = AxisLineColor;
		DrawInfiniteHorizontalLine(0f, screenRect, viewRect);
		DrawInfiniteVerticalLine(0f, screenRect, viewRect);
		GUI.color = Color.white;
		GUI.EndGroup();
	}

	private static int RemovePointsOptimizationFreq(int count)
	{
		int result = count + 1;
		if (count > 1000)
		{
			result = 5;
		}
		if (count > 1200)
		{
			result = 4;
		}
		if (count > 1400)
		{
			result = 3;
		}
		if (count > 1900)
		{
			result = 2;
		}
		return result;
	}
}
