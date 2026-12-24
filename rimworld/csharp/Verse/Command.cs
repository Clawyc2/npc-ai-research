using System;
using UnityEngine;
using Verse.Sound;

namespace Verse;

public abstract class Command
{
	public const float Size = 75f;

	public string defaultLabel;

	public string defaultDesc = "No description.";

	public Texture2D icon;

	public Vector2 iconProportions = Vector2.one;

	public bool iconOverdraw;

	public KeyCode hotKey;

	public SoundDef activateSound;

	public int groupKey;

	public string tutorHighlightTag;

	public bool disabled;

	public string disabledReason;

	protected readonly Texture2D BGTex = ContentFinder<Texture2D>.Get("UI/Widgets/DesButBG");

	protected readonly Texture2D MouseoverTex = ContentFinder<Texture2D>.Get("UI/Commands/Mouseover");

	protected readonly Texture2D MissingIconTex = BaseContent.BadTex;

	public virtual string Label => defaultLabel;

	public virtual string Desc => defaultDesc;

	public virtual bool Visible => true;

	public virtual SoundDef CurActivateSound => activateSound;

	protected virtual bool DoTooltip => true;

	public virtual ButtonState DoButton(Vector2 loc)
	{
		Rect rect = new Rect(loc.x, loc.y, 75f, 75f);
		bool flag = false;
		if (rect.Contains(Event.current.mousePosition))
		{
			flag = true;
			GUI.color = GenUI.MouseoverColor;
		}
		Texture2D badTex = icon;
		if (badTex == null)
		{
			badTex = BaseContent.BadTex;
		}
		GUI.DrawTexture(rect, BGTex);
		float num = 0.85f;
		Vector2 texProportions = iconProportions;
		if (iconOverdraw)
		{
			float num2 = (iconProportions.x + 2f) / iconProportions.x;
			float num3 = (iconProportions.y + 2f) / iconProportions.y;
			texProportions.x *= num2;
			texProportions.y *= num3;
			num *= Math.Min(num2, num3);
		}
		Widgets.DrawTextureFitted(new Rect(rect), badTex, num, texProportions);
		bool flag2 = false;
		if (hotKey != 0 && !CommandGridDrawer.drawnHotKeys.Contains(hotKey))
		{
			Rect rect2 = new Rect(rect.x + 5f, rect.y + 5f, 16f, 18f);
			GUI.DrawTexture(rect2, GenUI.GrayTextBG);
			Widgets.Label(rect2, hotKey.ToString());
			CommandGridDrawer.drawnHotKeys.Add(hotKey);
			if (Event.current.type == EventType.KeyDown && Event.current.keyCode == hotKey)
			{
				flag2 = true;
			}
		}
		if (Widgets.InvisibleButton(rect))
		{
			flag2 = true;
		}
		string label = Label;
		if (!label.NullOrEmpty())
		{
			float num4 = Text.CalcHeight(label, rect.width);
			num4 -= 2f;
			Rect rect3 = new Rect(rect.x, rect.yMax - num4 + 12f, rect.width, num4);
			GUI.DrawTexture(rect3, GenUI.GrayTextBG);
			GUI.color = Color.white;
			Text.Alignment = TextAnchor.UpperCenter;
			Widgets.Label(rect3, label);
			Text.Alignment = TextAnchor.UpperLeft;
			GUI.color = Color.white;
		}
		GUI.color = Color.white;
		if (DoTooltip)
		{
			TipSignal tip = defaultDesc;
			if (disabled && !disabledReason.NullOrEmpty())
			{
				tip.text = tip.text + "\n\nDISABLED: " + disabledReason;
			}
			TooltipHandler.TipRegion(rect, tip);
		}
		if (!tutorHighlightTag.NullOrEmpty())
		{
			TutorUIHighlighter.HighlightOpportunity(tutorHighlightTag, rect);
		}
		if (flag2)
		{
			return ButtonState.Clicked;
		}
		if (flag)
		{
			return ButtonState.Mouseover;
		}
		return ButtonState.Clear;
	}

	public virtual void Activate()
	{
		if (CurActivateSound != null)
		{
			CurActivateSound.PlayOneShotOnCamera();
		}
	}

	public virtual bool InheritMultiselectClicksFrom(Command other)
	{
		return true;
	}

	public virtual bool GroupsWith(Command other)
	{
		if (hotKey == other.hotKey && defaultLabel == other.defaultLabel && icon == other.icon)
		{
			return true;
		}
		if (groupKey == 0 || other.groupKey == 0)
		{
			return false;
		}
		if (groupKey == other.groupKey)
		{
			return true;
		}
		return false;
	}

	public void Disable(string reason = null)
	{
		disabled = true;
		disabledReason = reason;
	}

	public bool Matches(Command other)
	{
		return GetHashCode() == other.GetHashCode();
	}

	public override int GetHashCode()
	{
		int num = 0;
		num = 61254 + (int)hotKey * 397;
		int hashCode = icon.GetHashCode();
		if (hashCode != 0)
		{
			num *= hashCode;
		}
		int hashCode2 = defaultDesc.GetHashCode();
		if (hashCode2 != 0)
		{
			num *= hashCode2;
		}
		return num;
	}

	public override string ToString()
	{
		return "Command(label=" + defaultLabel + ", desc=" + defaultDesc + ")";
	}
}
