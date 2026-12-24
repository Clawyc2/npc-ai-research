using UnityEngine;

namespace Verse;

public class Listing_Hierarchy : Listing
{
	protected const float LineHeight = 21f;

	protected const float LineSpacing = 2f;

	protected const float NestLevelPixelWidth = 15f;

	protected const float OpenCloseWidgetSize = 18f;

	protected float labelWidth = 100f;

	protected float editAreaWidth = 250f;

	public float WholeColumnWidth => labelWidth + editAreaWidth;

	public Listing_Hierarchy(Rect rect, float labelColumnWidth)
		: base(rect)
	{
		Text.Font = GameFont.Tiny;
		Text.Alignment = TextAnchor.MiddleLeft;
		Text.WordWrap = false;
		labelWidth = labelColumnWidth;
		editAreaWidth = rect.width - labelColumnWidth;
	}

	public override void End()
	{
		base.End();
		Text.WordWrap = true;
		Text.Alignment = TextAnchor.UpperLeft;
	}

	protected void EndLine()
	{
		curY += 23f;
	}

	protected float XAtNestLevel(int nestLevel)
	{
		return (float)nestLevel * 15f;
	}

	protected void DrawLabelLeft(string label, string tipText, int nestLevel)
	{
		Rect rect = new Rect(0f, curY, labelWidth, 21f);
		rect.xMin = XAtNestLevel(nestLevel) + 18f;
		if (!tipText.NullOrEmpty())
		{
			if (rect.Contains(Event.current.mousePosition))
			{
				GUI.DrawTexture(rect, GenUI.HighlightTex);
			}
			TooltipHandler.TipRegion(rect, tipText);
		}
		Widgets.Label(rect, label);
	}

	protected bool DoOpenCloseWidget(HierarchyNode node)
	{
		if (!node.Openable)
		{
			return false;
		}
		float left = XAtNestLevel(node.nestLevel);
		Rect butRect = new Rect(left, curY, 18f, 18f);
		Texture2D tex = ((!node.isOpen) ? ButtonTex.Reveal : ButtonTex.Collapse);
		if (Widgets.ImageButton(butRect, tex))
		{
			node.isOpen = !node.isOpen;
			return true;
		}
		return false;
	}

	public void DrawInfoText(string text, int nestLevel)
	{
		Text.WordWrap = true;
		Rect rect = new Rect(0f, curY, WholeColumnWidth, 50f);
		rect.xMin = labelWidth;
		rect.height = Text.CalcHeight(text, rect.width);
		Widgets.Label(rect, text);
		curY += rect.height;
		Text.WordWrap = false;
	}

	public bool DoTextButton(string label)
	{
		Text.WordWrap = true;
		float num = Text.CalcHeight(label, WholeColumnWidth);
		Rect butRect = new Rect(0f, curY, WholeColumnWidth, num);
		bool result = Widgets.TextButton(butRect, label);
		curY += num;
		Text.WordWrap = false;
		return result;
	}

	public WidgetRow StartWidgetsRow(int nestLevel)
	{
		WidgetRow result = new WidgetRow(labelWidth, curY);
		curY += 24f;
		return result;
	}
}
