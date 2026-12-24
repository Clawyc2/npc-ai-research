using UnityEngine;
using VerseBase;

namespace Verse;

public abstract class EditWindow : Layer
{
	private const float TitleBarHeight = 24f;

	public string defaultTitle = "Unnamed window";

	public bool resizeable = true;

	private WindowResizer windowResizer = new WindowResizer();

	private bool dragging;

	private static readonly Texture TitleBackgroundTex = MaterialMaker.NewSolidColorTexture(new Color(0.15f, 0.15f, 0.2f, 0.8f));

	public virtual string Title => defaultTitle;

	public EditWindow()
	{
		SetCentered(500f, 500f);
		winRect.x = 5f;
		winRect.y = 5f;
		category = LayerCategory.Devtool;
		forcePause = false;
		thinMargin = true;
		doCloseX = true;
		reorderable = true;
	}

	public override void LayerOnGui()
	{
		if (dragging)
		{
			if (Event.current.type == EventType.MouseDrag)
			{
				Vector2 delta = Event.current.delta;
				winRect.x += delta.x;
				winRect.y += delta.y;
			}
			if (Event.current.type == EventType.MouseUp && Event.current.button == 0)
			{
				dragging = false;
			}
		}
		if (resizeable && Event.current.type != EventType.Repaint)
		{
			winRect = windowResizer.DoResizeControl(winRect);
		}
		base.LayerOnGui();
		if (resizeable && Event.current.type == EventType.Repaint)
		{
			winRect = windowResizer.DoResizeControl(winRect);
		}
	}

	private void DoDraggableTitleBar()
	{
		Rect rect = new Rect(winRect);
		rect.height = 24f;
		rect.xMin += 1f;
		rect.xMax -= 1f;
		rect.yMin += 1f;
		Text.Font = GameFont.Tiny;
		GUI.DrawTexture(rect, TitleBackgroundTex);
		Text.Alignment = TextAnchor.MiddleLeft;
		Rect rect2 = new Rect(rect);
		rect2.x += 6f;
		rect2.y += 1f;
		Widgets.Label(rect2, Title);
		Text.Alignment = TextAnchor.UpperLeft;
		if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && rect.Contains(Event.current.mousePosition))
		{
			dragging = true;
		}
	}

	protected override void DoWindowContents()
	{
		DoDraggableTitleBar();
		Rect rect = new Rect(winRect);
		rect.yMin += 24f;
		Rect innerRect = rect.GetInnerRect((!thinMargin) ? 18f : 4f);
		GUI.BeginGroup(innerRect);
		FillWindow(innerRect.AtZero());
		GUI.EndGroup();
	}
}
