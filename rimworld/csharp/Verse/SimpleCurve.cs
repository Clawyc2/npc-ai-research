using System;
using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public class SimpleCurve
{
	private List<CurvePoint> points = new List<CurvePoint>();

	[Unsaved]
	private SimpleCurveView view;

	public int PointsCount => points.Count;

	public IEnumerable<CurvePoint> AllPoints => points;

	public bool HasView => view != null;

	public SimpleCurveView View
	{
		get
		{
			if (view == null)
			{
				view = new SimpleCurveView();
				view.SetViewRectAround(this);
			}
			return view;
		}
	}

	public CurvePoint this[int i] => points[i];

	public IEnumerator<CurvePoint> GetEnumerator()
	{
		foreach (CurvePoint point in points)
		{
			yield return point;
		}
	}

	public void SetPoints(IEnumerable<CurvePoint> newPoints)
	{
		points.Clear();
		foreach (CurvePoint newPoint in newPoints)
		{
			points.Add(newPoint);
		}
		SortPoints();
	}

	public void AddPoint(float x, float y)
	{
		CurvePoint newPoint = new CurvePoint(x, y);
		AddPoint(newPoint);
	}

	public void AddPoint(CurvePoint newPoint)
	{
		points.Add(newPoint);
		SortPoints();
	}

	public void SortPoints()
	{
		Comparison<CurvePoint> comparison = delegate(CurvePoint a, CurvePoint b)
		{
			if (a.x < b.x)
			{
				return -1;
			}
			return (b.x < a.x) ? 1 : 0;
		};
		points.Sort(comparison);
	}

	public void RemovePointNear(CurvePoint point)
	{
		for (int i = 0; i < points.Count; i++)
		{
			if ((points[i].loc - point.loc).sqrMagnitude < 0.001f)
			{
				points.RemoveAt(i);
				break;
			}
		}
	}

	public float Evaluate(float x)
	{
		if (points.Count == 0)
		{
			Log.Error("Evaluating a SimpleCurve with no points.");
			return 0f;
		}
		if (x <= points[0].x)
		{
			return points[0].y;
		}
		if (x >= points[points.Count - 1].x)
		{
			return points[points.Count - 1].y;
		}
		CurvePoint curvePoint = points[points.Count - 1];
		CurvePoint curvePoint2 = null;
		for (int i = 0; i < points.Count; i++)
		{
			if (points[i].x >= x)
			{
				curvePoint = points[i];
				curvePoint2 = ((i <= 0) ? points[i] : points[i - 1]);
				break;
			}
		}
		float t = (x - curvePoint2.x) / (curvePoint.x - curvePoint2.x);
		return Mathf.Lerp(curvePoint2.y, curvePoint.y, t);
	}
}
