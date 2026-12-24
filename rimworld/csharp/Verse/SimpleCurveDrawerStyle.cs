using UnityEngine;

namespace Verse;

public class SimpleCurveDrawerStyle
{
	public bool DrawBackground { get; set; }

	public bool DrawBackgroundLines { get; set; }

	public bool DrawMeasure { get; set; }

	public bool DrawPoints { get; set; }

	public bool DrawLegend { get; set; }

	public bool DrawCurveMousePoint { get; set; }

	public bool OnlyPositiveValues { get; set; }

	public bool UseFixedSection { get; set; }

	public bool UseFixedScale { get; set; }

	public bool UseAntiAliasedLines { get; set; }

	public bool PointsRemoveOptimization { get; set; }

	public int MeasureLabelsXCount { get; set; }

	public int MeasureLabelsYCount { get; set; }

	public string LabelX { get; set; }

	public string LabelY { get; set; }

	public Vector2 FixedSection { get; set; }

	public Vector2 FixedScale { get; set; }

	public SimpleCurveDrawerStyle()
	{
		DrawBackground = false;
		DrawBackgroundLines = true;
		DrawMeasure = false;
		DrawPoints = true;
		DrawLegend = false;
		DrawCurveMousePoint = false;
		OnlyPositiveValues = false;
		UseFixedSection = false;
		UseFixedScale = false;
		UseAntiAliasedLines = false;
		PointsRemoveOptimization = false;
		MeasureLabelsXCount = 5;
		MeasureLabelsYCount = 5;
		LabelX = "x";
		LabelY = "y";
	}
}
