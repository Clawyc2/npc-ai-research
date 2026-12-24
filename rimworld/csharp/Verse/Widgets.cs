using System;
using RimWorld;
using UnityEngine;
using Verse.Sound;
using VerseBase;

namespace Verse;

public static class Widgets
{
	public const int CheckboxSize = 24;

	private const float RadioButtonSize = 32f;

	private const int FillableBarBorderWidth = 3;

	private const int MaxFillChangeArrowHeight = 16;

	private const int FillChangeArrowWidth = 8;

	private const float CloseButtonSize = 18f;

	private const float CloseButtonMargin = 4f;

	private static readonly GUIStyle emptyStyle = new GUIStyle();

	private static readonly Color InactiveColor = new Color(0.37f, 0.37f, 0.37f);

	private static readonly Texture2D DefaultBarBgTex = BaseContent.BlackTex;

	private static readonly Texture2D BarFullTexHor = MaterialMaker.NewSolidColorTexture(new Color(0.2f, 0.8f, 0.85f));

	public static readonly Texture2D CheckboxOnTex = ContentFinder<Texture2D>.Get("UI/Widgets/CheckOn");

	public static readonly Texture2D CheckboxOffTex = ContentFinder<Texture2D>.Get("UI/Widgets/CheckOff");

	public static readonly Texture2D CheckboxPartialTex = ContentFinder<Texture2D>.Get("UI/Widgets/CheckPartial");

	private static readonly Texture2D RadioButOnTex = ContentFinder<Texture2D>.Get("UI/Widgets/RadioButOn");

	private static readonly Texture2D RadioButOffTex = ContentFinder<Texture2D>.Get("UI/Widgets/RadioButOff");

	private static readonly Texture2D FillArrowTexRight = ContentFinder<Texture2D>.Get("UI/Widgets/FillChangeArrowRight");

	private static readonly Texture2D FillArrowTexLeft = ContentFinder<Texture2D>.Get("UI/Widgets/FillChangeArrowLeft");

	private static readonly Texture2D MenuBGAtlas = ContentFinder<Texture2D>.Get("UI/Widgets/MenuBG");

	private static readonly Texture2D TrainingBGAtlas = ContentFinder<Texture2D>.Get("UI/Widgets/TutorBG");

	private static readonly Texture2D ShadowAtlas = ContentFinder<Texture2D>.Get("UI/Widgets/DropShadow");

	private static readonly Texture2D SubmenuBGAtlas = ContentFinder<Texture2D>.Get("UI/Widgets/MenuSectionBG");

	private static readonly Texture2D ButtonBGAtlas = ContentFinder<Texture2D>.Get("UI/Widgets/ButtonBG");

	private static readonly Texture2D ButtonBGAtlasMouseover = ContentFinder<Texture2D>.Get("UI/Widgets/ButtonBGMouseover");

	private static readonly Texture2D ButtonBGAtlasClick = ContentFinder<Texture2D>.Get("UI/Widgets/ButtonBGClick");

	private static float FillableBarChangeRateDisplayRatio = 100000000f;

	public static int MaxFillableBarChangeRate = 3;

	private static readonly Color NormalOptionColor = new Color(0.8f, 0.85f, 1f);

	private static readonly Color MouseoverOptionColor = Color.yellow;

	public static void Label(Rect rect, GUIContent content)
	{
		GUI.Label(rect, content, Text.CurFontStyle);
	}

	public static void Label(Rect rect, string label)
	{
		GUI.Label(rect, label, Text.CurFontStyle);
	}

	public static void LabelCheckbox(Rect rect, string label, ref bool checkVal, bool inactive = false)
	{
		if (inactive)
		{
			GUI.color = InactiveColor;
		}
		Label(rect, label);
		Vector2 topLeft = new Vector2(rect.x + rect.width - 24f, rect.y);
		Checkbox(topLeft, ref checkVal, inactive);
		if (inactive)
		{
			GUI.color = Color.white;
		}
	}

	public static bool SelectableLabelCheckbox(Rect rect, string label, bool selected, ref bool checkVal)
	{
		if (selected)
		{
			GUI.DrawTexture(rect, GenUI.HighlightTex);
		}
		rect.width -= 24f;
		Vector2 topLeft = new Vector2(rect.x + rect.width - 24f, rect.y);
		Checkbox(topLeft, ref checkVal);
		return TextButtonNaked(rect, label);
	}

	public static void Checkbox(Vector2 topLeft, ref bool checkboxValue, bool inactive = false)
	{
		Checkbox(topLeft, ref checkboxValue, 24f, inactive);
	}

	public static void Checkbox(Vector2 topLeft, ref bool checkboxValue, float size, bool inactive = false)
	{
		if (inactive)
		{
			GUI.color = InactiveColor;
		}
		Texture2D tex = ((!checkboxValue) ? CheckboxOffTex : CheckboxOnTex);
		Rect rect = new Rect(topLeft.x, topLeft.y, size, size);
		MouseoverSounds.DoRegion(rect);
		if (ImageButton(rect, tex) && !inactive)
		{
			if (checkboxValue)
			{
				SoundDefOf.CheckboxTurnedOn.PlayOneShotOnCamera();
			}
			else
			{
				SoundDefOf.CheckboxTurnedOff.PlayOneShotOnCamera();
			}
			checkboxValue = !checkboxValue;
		}
		if (inactive)
		{
			GUI.color = Color.white;
		}
	}

	public static bool MultiCheckbox(Vector2 topLeft, MultiCheckboxState state, float size)
	{
		Texture2D tex = state switch
		{
			MultiCheckboxState.On => CheckboxOnTex, 
			MultiCheckboxState.Off => CheckboxOffTex, 
			_ => CheckboxPartialTex, 
		};
		Rect rect = new Rect(topLeft.x, topLeft.y, size, size);
		MouseoverSounds.DoRegion(rect);
		if (ImageButton(rect, tex))
		{
			if (state == MultiCheckboxState.Off || state == MultiCheckboxState.Partial)
			{
				SoundDefOf.CheckboxTurnedOn.PlayOneShotOnCamera();
			}
			else
			{
				SoundDefOf.CheckboxTurnedOff.PlayOneShotOnCamera();
			}
			return true;
		}
		return false;
	}

	public static bool LabelRadioButton(Rect screenRect, string labelText, bool chosen)
	{
		TextAnchor alignment = Text.Alignment;
		Text.Alignment = TextAnchor.MiddleLeft;
		Label(screenRect, labelText);
		Text.Alignment = alignment;
		Vector2 topLeft = new Vector2(screenRect.x + screenRect.width - 32f, screenRect.y + screenRect.height / 2f - 16f);
		return RadioButton(topLeft, chosen);
	}

	public static bool RadioButton(Vector2 topLeft, bool chosen)
	{
		Texture2D tex = ((!chosen) ? RadioButOffTex : RadioButOnTex);
		Rect rect = new Rect(topLeft.x, topLeft.y, 24f, 24f);
		MouseoverSounds.DoRegion(rect);
		bool flag = ImageButton(rect, tex);
		if (flag && !chosen)
		{
			SoundDefOf.RadioButtonClicked.PlayOneShotOnCamera();
		}
		return flag;
	}

	public static void FillableBar(Rect rect, float fillPercent)
	{
		FillableBar(rect, fillPercent, BarFullTexHor);
	}

	public static void FillableBar(Rect rect, float fillPercent, Texture2D fillTex)
	{
		bool doBlackBorder = rect.height > 15f && rect.width > 20f;
		FillableBar(rect, fillPercent, fillTex, doBlackBorder, DefaultBarBgTex);
	}

	public static void FillableBar(Rect screenRect, float fillPercent, Texture2D fillTex, bool doBlackBorder, Texture2D innerBGTex)
	{
		if (doBlackBorder)
		{
			GUI.DrawTexture(screenRect, BaseContent.BlackTex);
			screenRect = screenRect.GetInnerRect(3f);
		}
		if (innerBGTex != null)
		{
			GUI.DrawTexture(screenRect, innerBGTex);
		}
		screenRect.width *= fillPercent;
		GUI.DrawTexture(screenRect, fillTex);
	}

	public static void FillableBarLabeled(Rect rect, float fillPercent, int labelWidth, string label)
	{
		if (fillPercent < 0f)
		{
			fillPercent = 0f;
		}
		if (fillPercent > 1f)
		{
			fillPercent = 1f;
		}
		Rect rect2 = rect;
		rect2.width = labelWidth;
		Label(rect2, label);
		Rect rect3 = rect;
		rect3.x += labelWidth;
		rect3.width -= labelWidth;
		FillableBar(rect3, fillPercent);
	}

	public static void FillableBarChangeArrows(Rect barRect, float changeRate)
	{
		int changeRate2 = (int)(changeRate * FillableBarChangeRateDisplayRatio);
		FillableBarChangeArrows(barRect, changeRate2);
	}

	public static void FillableBarChangeArrows(Rect barRect, int changeRate)
	{
		if (changeRate != 0)
		{
			if (changeRate > MaxFillableBarChangeRate)
			{
				changeRate = MaxFillableBarChangeRate;
			}
			if (changeRate < -MaxFillableBarChangeRate)
			{
				changeRate = -MaxFillableBarChangeRate;
			}
			float num = barRect.height;
			if (num > 16f)
			{
				num = 16f;
			}
			int num2 = Math.Abs(changeRate);
			float top = barRect.y + barRect.height / 2f - num / 2f;
			float num3;
			float num4;
			Texture2D image;
			if (changeRate > 0)
			{
				num3 = barRect.x + barRect.width + 2f;
				num4 = 8f;
				image = FillArrowTexRight;
			}
			else
			{
				num3 = barRect.x - 8f - 2f;
				num4 = -8f;
				image = FillArrowTexLeft;
			}
			for (int i = 0; i < num2; i++)
			{
				Rect position = new Rect(num3, top, 8f, num);
				GUI.DrawTexture(position, image);
				num3 += num4;
			}
		}
	}

	public static bool CloseButtonFor(Rect rectToClose)
	{
		Rect butRect = new Rect(rectToClose.x + rectToClose.width - 18f - 4f, rectToClose.y + 4f, 18f, 18f);
		return ImageButton(butRect, ButtonTex.CloseXSmall);
	}

	public static bool InvisibleButton(Rect ButRect)
	{
		return GUI.Button(ButRect, string.Empty, emptyStyle);
	}

	public static bool TextButton(Rect butRect, string label)
	{
		return TextButton(butRect, label, drawBackground: true, doMouseoverSound: false, NormalOptionColor);
	}

	public static bool TextButtonNaked(Rect butRect, string label)
	{
		return TextButton(butRect, label, drawBackground: false, doMouseoverSound: false, NormalOptionColor);
	}

	public static bool TextButton(Rect rect, string label, bool doMouseoverSound, bool drawBackground = false)
	{
		return TextButton(rect, label, drawBackground, doMouseoverSound, NormalOptionColor);
	}

	public static bool TextButton(Rect rect, string label, bool drawBackground, bool doMouseoverSound, Color optionColor)
	{
		if (drawBackground)
		{
			Texture2D atlas = ButtonBGAtlas;
			if (rect.Contains(Event.current.mousePosition))
			{
				atlas = ButtonBGAtlasMouseover;
				if (Input.GetMouseButton(0))
				{
					atlas = ButtonBGAtlasClick;
				}
			}
			DrawAtlas(rect, atlas);
		}
		if (doMouseoverSound)
		{
			MouseoverSounds.DoRegion(rect);
		}
		if (!drawBackground)
		{
			GUI.color = optionColor;
			if (rect.Contains(Event.current.mousePosition))
			{
				GUI.color = MouseoverOptionColor;
			}
		}
		if (drawBackground)
		{
			Text.Alignment = TextAnchor.MiddleCenter;
		}
		else
		{
			Text.Alignment = TextAnchor.MiddleLeft;
		}
		Label(rect, label);
		Text.Alignment = TextAnchor.UpperLeft;
		GUI.color = Color.white;
		return InvisibleButton(rect);
	}

	public static bool ImageButton(Rect butRect, Texture2D tex)
	{
		return ImageButton(butRect, tex, Color.white);
	}

	public static bool ImageButton(Rect butRect, Texture2D tex, Color baseColor)
	{
		if (butRect.Contains(Event.current.mousePosition))
		{
			GUI.color = GenUI.MouseoverColor;
		}
		GUI.DrawTexture(butRect, tex);
		GUI.color = baseColor;
		return InvisibleButton(butRect);
	}

	public static void DrawHighlight(Rect rect)
	{
		GUI.DrawTexture(rect, GenUI.HighlightTex);
	}

	public static void DrawWindow(Rect rect)
	{
		TooltipHandler.ClearTooltipsFrom(rect);
		DrawShadowAround(rect);
		DrawAtlas(rect, MenuBGAtlas);
	}

	public static void DrawWindowTutor(Rect rect)
	{
		TooltipHandler.ClearTooltipsFrom(rect);
		DrawShadowAround(rect);
		DrawAtlas(rect, TrainingBGAtlas);
	}

	public static void DrawShadowAround(Rect rect)
	{
		Rect innerRect = rect.GetInnerRect(-9f);
		innerRect.x += 2f;
		innerRect.y += 2f;
		DrawAtlas(innerRect, ShadowAtlas);
	}

	public static void DrawMenuSection(Rect rect)
	{
		DrawMenuSection(rect, drawTop: true);
	}

	public static void DrawMenuSection(Rect rect, bool drawTop)
	{
		DrawAtlas(rect, SubmenuBGAtlas, drawTop);
	}

	public static void DrawAtlas(Rect rect, Texture2D atlas)
	{
		DrawAtlas(rect, atlas, drawTop: true);
	}

	public static void DrawAtlas(Rect rect, Texture2D atlas, bool drawTop)
	{
		float num = (float)atlas.width * 0.25f;
		GUI.BeginGroup(rect);
		Rect texRect;
		Rect drawRect;
		if (drawTop)
		{
			drawRect = new Rect(0f, 0f, num, num);
			texRect = new Rect(0f, 0f, 0.25f, 0.25f);
			DrawTexturePart(drawRect, texRect, atlas);
			drawRect = new Rect(rect.width - num, 0f, num, num);
			texRect = new Rect(0.75f, 0f, 0.25f, 0.25f);
			DrawTexturePart(drawRect, texRect, atlas);
		}
		drawRect = new Rect(0f, rect.height - num, num, num);
		texRect = new Rect(0f, 0.75f, 0.25f, 0.25f);
		DrawTexturePart(drawRect, texRect, atlas);
		drawRect = new Rect(rect.width - num, rect.height - num, num, num);
		texRect = new Rect(0.75f, 0.75f, 0.25f, 0.25f);
		DrawTexturePart(drawRect, texRect, atlas);
		drawRect = new Rect(num, num, rect.width - num * 2f, rect.height - num * 2f);
		if (!drawTop)
		{
			drawRect.height += num;
			drawRect.y -= num;
		}
		DrawTexturePart(texRect: new Rect(0.25f, 0.25f, 0.5f, 0.5f), drawRect: drawRect, Tex: atlas);
		if (drawTop)
		{
			drawRect = new Rect(num, 0f, rect.width - num * 2f, num);
			texRect = new Rect(0.25f, 0f, 0.5f, 0.25f);
			DrawTexturePart(drawRect, texRect, atlas);
		}
		drawRect = new Rect(num, rect.height - num, rect.width - num * 2f, num);
		texRect = new Rect(0.25f, 0.75f, 0.5f, 0.25f);
		DrawTexturePart(drawRect, texRect, atlas);
		drawRect = new Rect(0f, num, num, rect.height - num * 2f);
		if (!drawTop)
		{
			drawRect.height += num;
			drawRect.y -= num;
		}
		DrawTexturePart(texRect: new Rect(0f, 0.25f, 0.25f, 0.5f), drawRect: drawRect, Tex: atlas);
		drawRect = new Rect(rect.width - num, num, num, rect.height - num * 2f);
		if (!drawTop)
		{
			drawRect.height += num;
			drawRect.y -= num;
		}
		DrawTexturePart(texRect: new Rect(0.75f, 0.25f, 0.25f, 0.5f), drawRect: drawRect, Tex: atlas);
		GUI.EndGroup();
	}

	public static Rect ToUVRect(this Rect r, Vector2 texSize)
	{
		return new Rect(r.x / texSize.x, r.y / texSize.y, r.width / texSize.x, r.height / texSize.y);
	}

	public static void DrawTexturePart(Rect drawRect, Rect texRect, Texture2D Tex)
	{
		GUI.BeginGroup(drawRect);
		Rect position = new Rect((0f - texRect.x) * (drawRect.width / texRect.width), (0f - texRect.y) * (drawRect.height / texRect.height), drawRect.width / texRect.width, drawRect.height / texRect.height);
		GUI.DrawTexture(position, Tex);
		GUI.EndGroup();
	}

	public static Vector2 BeginScrollView(Rect outRect, Vector2 scrollPosition, Rect viewRect)
	{
		Vector2 result = GUI.BeginScrollView(outRect, scrollPosition, viewRect);
		if (Event.current.type == EventType.MouseDown)
		{
			return scrollPosition;
		}
		return result;
	}

	public static void EndScrollView()
	{
		GUI.EndScrollView();
	}

	public static string TextField(Rect rect, string text)
	{
		return GUI.TextField(rect, text, Text.CurTextFieldStyle);
	}

	public static void InfoButton(float x, float y, Def def, PawnKindDef pawnKindDef = null)
	{
		Rect butRect = new Rect(x, y, 24f, 24f);
		if (ImageButton(butRect, ButtonTex.Info))
		{
			Find.LayerStack.Add(new Dialog_DefCard(def, pawnKindDef));
		}
	}

	public static void DrawTextureFitted(Rect outerRect, Texture2D tex, float scale)
	{
		DrawTextureFitted(outerRect, tex, scale, new Vector2(tex.width, tex.height));
	}

	public static void DrawTextureFitted(Rect outerRect, Texture2D tex, float scale, Vector2 texProportions)
	{
		Rect position = new Rect(0f, 0f, texProportions.x, texProportions.y);
		float num = ((!(position.width / position.height < outerRect.width / outerRect.height)) ? (outerRect.width / position.width) : (outerRect.height / position.height));
		num *= scale;
		position.width *= num;
		position.height *= num;
		position.x = outerRect.x + outerRect.width / 2f - position.width / 2f;
		position.y = outerRect.y + outerRect.height / 2f - position.height / 2f;
		GUI.DrawTexture(position, tex);
	}
}
