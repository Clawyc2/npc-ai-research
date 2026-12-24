using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Verse;

public class EditWindow_CurveEditor : EditWindow
{
	private const float ViewDragPanSpeed = 0.002f;

	private const float ScrollZoomSpeed = 0.025f;

	private const float PointClickDistanceLimit = 7f;

	private SimpleCurve curve;

	public List<float> debugInputValues;

	private CurvePoint draggingPoint;

	private int draggingButton = -1;

	public static readonly Texture2D QuickZoomHor1Tex = ContentFinder<Texture2D>.Get("UI/Buttons/Dev/QuickZoomHor1");

	public static readonly Texture2D QuickZoomHor100Tex = ContentFinder<Texture2D>.Get("UI/Buttons/Dev/QuickZoomHor100");

	public static readonly Texture2D QuickZoomHor20kTex = ContentFinder<Texture2D>.Get("UI/Buttons/Dev/QuickZoomHor20k");

	public static readonly Texture2D QuickZoomVer1Tex = ContentFinder<Texture2D>.Get("UI/Buttons/Dev/QuickZoomVer1");

	public static readonly Texture2D QuickZoomVer100Tex = ContentFinder<Texture2D>.Get("UI/Buttons/Dev/QuickZoomVer100");

	public static readonly Texture2D QuickZoomVer20kTex = ContentFinder<Texture2D>.Get("UI/Buttons/Dev/QuickZoomVer20k");

	private bool DraggingView => draggingButton >= 0;

	public EditWindow_CurveEditor(SimpleCurve curve, string title)
	{
		this.curve = curve;
		defaultTitle = title;
		SetCentered(new Vector2(600f, 400f));
	}

	protected override void FillWindow(Rect inRect)
	{
		WidgetRow widgetRow = new WidgetRow(0f, 0f);
		if (widgetRow.DoIconButton(ButtonTex.CenterOnPointsTex, "Center view around points."))
		{
			curve.View.SetViewRectAround(curve);
		}
		if (widgetRow.DoIconButton(ButtonTex.CurveResetTex, "Reset to growth from 0 to 1."))
		{
			List<CurvePoint> list = new List<CurvePoint>();
			list.Add(new CurvePoint(0f, 0f));
			list.Add(new CurvePoint(1f, 1f));
			curve.SetPoints(list);
			curve.View.SetViewRectAround(curve);
		}
		if (widgetRow.DoIconButton(QuickZoomHor1Tex, "Reset horizontal zoom to 0-1"))
		{
			curve.View.rect.xMin = 0f;
			curve.View.rect.xMax = 1f;
		}
		if (widgetRow.DoIconButton(QuickZoomHor100Tex, "Reset horizontal zoom to 0-100"))
		{
			curve.View.rect.xMin = 0f;
			curve.View.rect.xMax = 100f;
		}
		if (widgetRow.DoIconButton(QuickZoomHor20kTex, "Reset horizontal zoom to 0-20,000"))
		{
			curve.View.rect.xMin = 0f;
			curve.View.rect.xMax = 20000f;
		}
		if (widgetRow.DoIconButton(QuickZoomVer1Tex, "Reset vertical zoom to 0-1"))
		{
			curve.View.rect.yMin = 0f;
			curve.View.rect.yMax = 1f;
		}
		if (widgetRow.DoIconButton(QuickZoomVer100Tex, "Reset vertical zoom to 0-100"))
		{
			curve.View.rect.yMin = 0f;
			curve.View.rect.yMax = 100f;
		}
		if (widgetRow.DoIconButton(QuickZoomVer20kTex, "Reset vertical zoom to 0-20,000"))
		{
			curve.View.rect.yMin = 0f;
			curve.View.rect.yMax = 20000f;
		}
		Rect screenRect = new Rect(inRect.AtZero());
		screenRect.yMin += 26f;
		screenRect.yMax -= 24f;
		DoCurveEditor(screenRect);
	}

	private void DoCurveEditor(Rect screenRect)
	{
		Widgets.DrawMenuSection(screenRect);
		SimpleCurveDrawer.DrawCurve(curve, screenRect);
		Vector2 mousePosition = Event.current.mousePosition;
		if (screenRect.Contains(mousePosition))
		{
			Rect rect = new Rect(mousePosition.x + 8f, mousePosition.y + 18f, 100f, 100f);
			Vector2 v = SimpleCurveDrawer.ScreenToCurveCoords(mousePosition, screenRect, curve.View.rect);
			Widgets.Label(rect, v.ToStringTwoDigits());
		}
		Rect rect2 = new Rect(0f, 0f, 50f, 24f);
		rect2.x = screenRect.x;
		rect2.y = screenRect.y + screenRect.height / 2f - 12f;
		string s = Widgets.TextField(rect2, curve.View.rect.x.ToString());
		if (float.TryParse(s, out var result))
		{
			curve.View.rect.x = result;
		}
		rect2.x = screenRect.xMax - rect2.width;
		rect2.y = screenRect.y + screenRect.height / 2f - 12f;
		s = Widgets.TextField(rect2, curve.View.rect.xMax.ToString());
		if (float.TryParse(s, out result))
		{
			curve.View.rect.xMax = result;
		}
		rect2.x = screenRect.x + screenRect.width / 2f - rect2.width / 2f;
		rect2.y = screenRect.yMax - rect2.height;
		s = Widgets.TextField(rect2, curve.View.rect.y.ToString());
		if (float.TryParse(s, out result))
		{
			curve.View.rect.y = result;
		}
		rect2.x = screenRect.x + screenRect.width / 2f - rect2.width / 2f;
		rect2.y = screenRect.y;
		s = Widgets.TextField(rect2, curve.View.rect.yMax.ToString());
		if (float.TryParse(s, out result))
		{
			curve.View.rect.yMax = result;
		}
		if (screenRect.Contains(Event.current.mousePosition))
		{
			if (Event.current.type == EventType.ScrollWheel)
			{
				float num = -1f * Event.current.delta.y * 0.025f;
				float num2 = curve.View.rect.center.x - curve.View.rect.x;
				float num3 = curve.View.rect.center.y - curve.View.rect.y;
				curve.View.rect.xMin += num2 * num;
				curve.View.rect.xMax -= num2 * num;
				curve.View.rect.yMin += num3 * num;
				curve.View.rect.yMax -= num3 * num;
				Event.current.Use();
			}
			if (Event.current.type == EventType.MouseDown && (Event.current.button == 0 || Event.current.button == 2))
			{
				draggingPoint = PointsNearMouse(screenRect).FirstOrDefault();
				if (draggingPoint == null)
				{
					draggingButton = Event.current.button;
				}
				Event.current.Use();
			}
			if (Event.current.type == EventType.MouseDown && Event.current.button == 1)
			{
				Vector2 mouseCurveCoords = SimpleCurveDrawer.ScreenToCurveCoords(Event.current.mousePosition, screenRect, curve.View.rect);
				List<FloatMenuOption> list = new List<FloatMenuOption>();
				list.Add(new FloatMenuOption("Add point at " + mouseCurveCoords.ToString(), delegate
				{
					curve.AddPoint(new CurvePoint(mouseCurveCoords));
				}));
				foreach (CurvePoint item in PointsNearMouse(screenRect))
				{
					CurvePoint localPoint = item;
					list.Add(new FloatMenuOption("Remove point at " + localPoint.ToString(), delegate
					{
						curve.RemovePointNear(localPoint);
					}));
				}
				Find.LayerStack.Add(new Layer_FloatMenu(list));
				Event.current.Use();
			}
		}
		if (draggingPoint != null)
		{
			draggingPoint.loc = SimpleCurveDrawer.ScreenToCurveCoords(Event.current.mousePosition, screenRect, curve.View.rect);
			curve.SortPoints();
			if (Event.current.type == EventType.MouseUp && Event.current.button == 0)
			{
				draggingPoint = null;
				Event.current.Use();
			}
		}
		if (DraggingView)
		{
			if (Event.current.type == EventType.MouseDrag)
			{
				Vector2 delta = Event.current.delta;
				curve.View.rect.x -= delta.x * curve.View.rect.width * 0.002f;
				curve.View.rect.y += delta.y * curve.View.rect.height * 0.002f;
				Event.current.Use();
			}
			if (Event.current.type == EventType.MouseUp && Event.current.button == draggingButton)
			{
				draggingButton = -1;
			}
		}
	}

	private IEnumerable<CurvePoint> PointsNearMouse(Rect screenRect)
	{
		GUI.BeginGroup(screenRect);
		foreach (CurvePoint point in curve)
		{
			Vector2 screenPoint = SimpleCurveDrawer.CurveToScreenCoordsInsideScreenRect(point.loc, screenRect, curve.View.rect);
			if ((screenPoint - Event.current.mousePosition).sqrMagnitude < 49f)
			{
				yield return point;
			}
		}
		GUI.EndGroup();
	}
}
