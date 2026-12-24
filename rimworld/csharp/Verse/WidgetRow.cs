using UnityEngine;

namespace Verse;

public class WidgetRow
{
	private const float ButtonSize = 24f;

	public const float Height = 24f;

	private float curX;

	private float y;

	private UIDirection growDirection;

	public float FinalX => curX;

	public WidgetRow()
	{
	}

	public WidgetRow(float x, float y, UIDirection growDirection = UIDirection.Right)
	{
		Init(x, y, growDirection);
	}

	public void Init(float x, float y, UIDirection growDirection = UIDirection.Right)
	{
		this.growDirection = growDirection;
		curX = x;
		this.y = y;
	}

	private float LeftX(float elementWidth)
	{
		if (growDirection == UIDirection.Right)
		{
			return curX;
		}
		return curX - elementWidth;
	}

	private void IncrementX(float amount)
	{
		if (growDirection == UIDirection.Right)
		{
			curX += amount;
		}
		else
		{
			curX -= amount;
		}
	}

	public bool DoIconButton(Texture2D tex)
	{
		return DoIconButton(tex, string.Empty);
	}

	public bool DoIconButton(Texture2D tex, string tooltip)
	{
		Rect rect = new Rect(LeftX(24f), y, 24f, 24f);
		bool result = Widgets.ImageButton(rect, tex);
		IncrementX(28f);
		if (tooltip != string.Empty)
		{
			TooltipHandler.TipRegion(rect, tooltip);
		}
		return result;
	}

	public void DoIconButtonGap()
	{
		IncrementX(28f);
	}

	public void DoIconToggle(ref bool toggleable, Texture2D tex, string tooltip)
	{
		Rect rect = new Rect(LeftX(24f), y, 24f, 24f);
		bool flag = Widgets.ImageButton(rect, tex);
		IncrementX(28f);
		if (!tooltip.NullOrEmpty())
		{
			TooltipHandler.TipRegion(rect, tooltip);
		}
		Rect position = new Rect(rect.x + rect.width / 2f, rect.y, rect.height / 2f, rect.height / 2f);
		Texture2D image = ((!toggleable) ? Widgets.CheckboxOffTex : Widgets.CheckboxOnTex);
		GUI.DrawTexture(position, image);
		if (flag)
		{
			toggleable = !toggleable;
		}
	}

	public bool DoTextButton(string label, string tooltip)
	{
		float num = Text.CalcSize(label).x + 12f;
		Rect rect = new Rect(LeftX(num), y, num, 24f);
		Text.Font = GameFont.Tiny;
		bool result = Widgets.TextButton(rect, label);
		IncrementX(rect.width + 4f);
		if (tooltip != string.Empty)
		{
			TooltipHandler.TipRegion(rect, tooltip);
		}
		return result;
	}

	public void DoLabel(string text)
	{
		float x = Text.CalcSize(text).x;
		Rect rect = new Rect(LeftX(x), y, x, 24f);
		IncrementX(2f);
		Widgets.Label(rect, text);
		IncrementX(2f);
		IncrementX(rect.width);
	}
}
