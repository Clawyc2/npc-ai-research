using System;
using UnityEngine;
using Verse.Sound;

namespace Verse;

public class Listing_Standard : Listing
{
	private const float DefSelectionLineHeight = 21f;

	protected float curX;

	public Listing_Standard(Rect rect, GameFont font)
		: base(rect)
	{
		Text.Font = font;
	}

	public Listing_Standard(Rect rect)
		: base(rect)
	{
		Text.Font = GameFont.Small;
	}

	public void DoLabel(string lab)
	{
		DoLabel(lab, 10f);
	}

	public void DoLabel(string lab, float spaceAfter)
	{
		float num = Text.CalcHeight(lab, base.ColumnWidth);
		CheckLoop(num);
		Rect rect = new Rect(curX, curY, base.ColumnWidth, num);
		Widgets.Label(rect, lab);
		curY += num + spaceAfter;
	}

	public string DoTextField(string text)
	{
		CheckLoop(28f);
		Rect rect = new Rect(curX, curY, base.ColumnWidth, 28f);
		string result = Widgets.TextField(rect, text);
		curY += 28f;
		return result;
	}

	public void DoHeading(string text)
	{
		Text.Font = GameFont.Medium;
		DoLabel(text);
		Text.Font = GameFont.Small;
	}

	public float DoSlider(float val, float min, float max)
	{
		CheckLoop(30f);
		Rect position = new Rect(curX, curY, base.ColumnWidth, 30f);
		GUI.skin.horizontalSlider.alignment = TextAnchor.MiddleCenter;
		float result = GUI.HorizontalSlider(position, val, min, max);
		curY += 30f;
		return result;
	}

	public void DoLabelCheckbox(string label, ref bool checkVal)
	{
		CheckLoop(34f);
		Widgets.LabelCheckbox(new Rect(curX, curY, base.ColumnWidth, 30f), label, ref checkVal);
		curY += 34f;
	}

	public bool DoSelectableLabelCheckbox(string label, bool selected, ref bool checkVal)
	{
		CheckLoop(34f);
		bool result = Widgets.SelectableLabelCheckbox(new Rect(curX, curY, base.ColumnWidth, 30f), label, selected, ref checkVal);
		curY += 34f;
		return result;
	}

	public bool DoRadioButton(string label, bool active)
	{
		CheckLoop(34f);
		bool result = Widgets.LabelRadioButton(new Rect(curX, curY, base.ColumnWidth, 30f), label, active);
		curY += 34f;
		return result;
	}

	public void DoGap()
	{
		curY += 12f;
	}

	public bool DoButton(string label)
	{
		CheckLoop(34f);
		bool result = Widgets.TextButton(new Rect(curX, curY, base.ColumnWidth, 30f), label);
		curY += 34f;
		return result;
	}

	public bool DoButtonDebugOption(string label)
	{
		CheckLoop(24f);
		Text.Font = GameFont.Tiny;
		bool result = Widgets.TextButton(new Rect(curX, curY, base.ColumnWidth, 22f), label);
		curY += 24f;
		return result;
	}

	public override bool DoImageButton(Texture2D tex, float width, float height)
	{
		CheckLoop(height + 4f);
		bool result = Widgets.ImageButton(new Rect(curX, curY, width, height), tex);
		curY += height + 4f;
		return result;
	}

	public void DoIntAdjuster(ref int val, int countChange, int min = 0)
	{
		CheckLoop(24f);
		Rect butRect = new Rect(0f, curY, 42f, 24f);
		if (Widgets.TextButton(butRect, "-" + countChange))
		{
			SoundDef.Named("TickLow").PlayOneShotOnCamera();
			val -= countChange;
			if (val < min)
			{
				val = min;
			}
		}
		butRect.x += butRect.width + 2f;
		if (Widgets.TextButton(butRect, "+" + countChange))
		{
			SoundDef.Named("TickHigh").PlayOneShotOnCamera();
			val += countChange;
			if (val < min)
			{
				val = min;
			}
		}
		curY += 26f;
	}

	public void DoIntSetter(ref int val, int target, string label, float width = 42f)
	{
		CheckLoop(24f);
		Rect butRect = new Rect(0f, curY, width, 24f);
		if (Widgets.TextButton(butRect, label))
		{
			SoundDef.Named("TickLow").PlayOneShotOnCamera();
			val = target;
		}
		curY += 26f;
	}

	public void NewColumn()
	{
		curY = 0f;
		curX += base.ColumnWidth + 17f;
	}

	private void CheckLoop(float neededHeight)
	{
		if (curY + neededHeight > listingRect.height)
		{
			NewColumn();
		}
	}

	public bool DoSelectableDef(string name, bool selected, Action deleteCallback)
	{
		Text.Font = GameFont.Tiny;
		float width = listingRect.width - 21f;
		Text.Alignment = TextAnchor.MiddleLeft;
		Rect rect = new Rect(curX, curY, width, 21f);
		if (selected)
		{
			Widgets.DrawHighlight(rect);
		}
		if (rect.Contains(Event.current.mousePosition))
		{
			GenUI.DrawBox(rect);
		}
		Text.WordWrap = false;
		Widgets.Label(rect, name);
		Text.WordWrap = true;
		if (deleteCallback != null)
		{
			Rect butRect = new Rect(rect.xMax, rect.y, 21f, 21f);
			if (Widgets.ImageButton(butRect, ButtonTex.DeleteX))
			{
				deleteCallback();
			}
		}
		Text.Alignment = TextAnchor.UpperLeft;
		curY += 21f;
		return Widgets.InvisibleButton(rect);
	}
}
