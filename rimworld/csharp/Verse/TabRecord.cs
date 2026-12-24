using System;
using UnityEngine;

namespace Verse;

public class TabRecord
{
	private const float TabEndWidth = 30f;

	private const float TabMiddleGraphicWidth = 4f;

	public string label = "Tab";

	public Action clickedAction;

	public bool selected;

	private static readonly Texture2D TabAtlasTex = ContentFinder<Texture2D>.Get("UI/Widgets/TabAtlas");

	public TabRecord(string label, Action clickedAction, bool selected)
	{
		this.label = label;
		this.clickedAction = clickedAction;
		this.selected = selected;
	}

	public void Draw(Rect rect)
	{
		Rect drawRect = new Rect(rect);
		drawRect.width = 30f;
		Rect drawRect2 = new Rect(rect);
		drawRect2.width = 30f;
		drawRect2.x = rect.x + rect.width - 30f;
		Rect texRect = new Rect(17f / 32f, 0f, 15f / 32f, 1f);
		Rect drawRect3 = new Rect(rect);
		drawRect3.x += drawRect.width;
		drawRect3.width -= 60f;
		Rect texRect2 = new Rect(30f, 0f, 4f, TabAtlasTex.height).ToUVRect(new Vector2(TabAtlasTex.width, TabAtlasTex.height));
		Widgets.DrawTexturePart(drawRect, new Rect(0f, 0f, 15f / 32f, 1f), TabAtlasTex);
		Widgets.DrawTexturePart(drawRect3, texRect2, TabAtlasTex);
		Widgets.DrawTexturePart(drawRect2, texRect, TabAtlasTex);
		Rect rect2 = rect;
		if (rect.Contains(Event.current.mousePosition))
		{
			GUI.color = Color.yellow;
			rect2.x += 2f;
			rect2.y -= 2f;
		}
		Widgets.Label(rect2, label);
		GUI.color = Color.white;
		if (!selected)
		{
			Rect drawRect4 = new Rect(rect);
			drawRect4.y += rect.height;
			drawRect4.y -= 1f;
			drawRect4.height = 1f;
			Widgets.DrawTexturePart(texRect: new Rect(0.5f, 0.01f, 0.01f, 0.01f), drawRect: drawRect4, Tex: TabAtlasTex);
		}
	}
}
