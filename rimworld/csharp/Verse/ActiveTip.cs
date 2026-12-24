using UnityEngine;

namespace Verse;

public class ActiveTip
{
	public TipSignal signal;

	public double firstTriggerTime;

	public int lastTriggerFrame;

	public ActiveTip(TipSignal signal)
	{
		this.signal = signal;
	}

	public ActiveTip(ActiveTip cloneSource)
	{
		signal = cloneSource.signal;
		firstTriggerTime = cloneSource.firstTriggerTime;
		lastTriggerFrame = cloneSource.lastTriggerFrame;
	}

	public float DrawTooltip(float OffsetVerticalAwayFromMouse)
	{
		Text.Font = GameFont.Tiny;
		string text = ((signal.textGetter == null) ? signal.text : signal.textGetter());
		Vector2 vector = Text.CalcSize(text);
		if (vector.x > 200f)
		{
			vector.x = 200f;
			vector.y = Text.CalcHeight(text, vector.x);
		}
		Rect rect = new Rect(0f, 0f, vector.x, vector.y);
		rect = rect.GetInnerRect(-4f);
		Vector3 vector2 = Event.current.mousePosition;
		if (vector2.y + 14f + rect.height < (float)Screen.height)
		{
			rect.y = vector2.y + 14f + OffsetVerticalAwayFromMouse;
		}
		else
		{
			rect.y = vector2.y - 5f - rect.height - OffsetVerticalAwayFromMouse;
		}
		if (vector2.x + 16f + rect.width < (float)Screen.width)
		{
			rect.x = vector2.x + 16f;
		}
		else
		{
			rect.x = vector2.x - 4f - rect.width;
		}
		Widgets.DrawShadowAround(rect);
		GUI.DrawTexture(rect, BaseContent.BlackTex);
		Widgets.Label(rect.GetInnerRect(4f), text);
		GenUI.DrawBox(rect, 1);
		return rect.height;
	}
}
