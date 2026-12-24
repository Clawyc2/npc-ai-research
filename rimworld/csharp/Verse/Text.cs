using UnityEngine;

namespace Verse;

public static class Text
{
	private static GameFont fontInt;

	private static TextAnchor alignmentInt;

	private static bool wordWrapInt;

	public static readonly GUIStyle[] fontStyles;

	public static readonly GUIStyle[] textFieldStyles;

	public static GameFont Font
	{
		get
		{
			return fontInt;
		}
		set
		{
			fontInt = value;
		}
	}

	public static TextAnchor Alignment
	{
		get
		{
			return alignmentInt;
		}
		set
		{
			alignmentInt = value;
		}
	}

	public static bool WordWrap
	{
		get
		{
			return wordWrapInt;
		}
		set
		{
			wordWrapInt = value;
		}
	}

	public static GUIStyle CurFontStyle
	{
		get
		{
			GUIStyle gUIStyle = fontStyles[1];
			switch (fontInt)
			{
			case GameFont.Tiny:
				gUIStyle = fontStyles[0];
				break;
			case GameFont.Small:
				gUIStyle = fontStyles[1];
				break;
			case GameFont.Medium:
				gUIStyle = fontStyles[2];
				break;
			default:
				Log.Error("CurFontStyle with undefined curFont.");
				break;
			}
			gUIStyle.alignment = alignmentInt;
			gUIStyle.wordWrap = wordWrapInt;
			return gUIStyle;
		}
	}

	public static GUIStyle CurTextFieldStyle
	{
		get
		{
			GUIStyle result = textFieldStyles[1];
			switch (fontInt)
			{
			case GameFont.Tiny:
				result = textFieldStyles[0];
				break;
			case GameFont.Small:
				result = textFieldStyles[1];
				break;
			case GameFont.Medium:
				result = textFieldStyles[2];
				break;
			default:
				Log.Error("CurFontStyle with undefined curFont.");
				break;
			}
			return result;
		}
	}

	static Text()
	{
		fontInt = GameFont.Small;
		alignmentInt = TextAnchor.UpperLeft;
		wordWrapInt = true;
		fontStyles = new GUIStyle[3];
		textFieldStyles = new GUIStyle[3];
		fontStyles[0] = new GUIStyle(GUI.skin.label);
		fontStyles[0].font = (Font)Resources.Load("Fonts/Tiny");
		fontStyles[1] = new GUIStyle(GUI.skin.label);
		fontStyles[1].font = (Font)Resources.Load("Fonts/Small");
		fontStyles[2] = new GUIStyle(GUI.skin.label);
		fontStyles[2].font = (Font)Resources.Load("Fonts/Medium");
		textFieldStyles[0] = new GUIStyle(GUI.skin.textField);
		textFieldStyles[0].font = (Font)Resources.Load("Fonts/Tiny");
		textFieldStyles[1] = new GUIStyle(GUI.skin.textField);
		textFieldStyles[1].font = (Font)Resources.Load("Fonts/Small");
		textFieldStyles[2] = new GUIStyle(GUI.skin.textField);
		textFieldStyles[2].font = (Font)Resources.Load("Fonts/Medium");
		GUIStyle[] array = textFieldStyles;
		foreach (GUIStyle gUIStyle in array)
		{
			gUIStyle.alignment = TextAnchor.MiddleLeft;
			gUIStyle.contentOffset = new Vector2(2f, 0f);
		}
		GUI.skin.settings.doubleClickSelectsWord = true;
	}

	public static float CalcHeight(string text, float width)
	{
		return CurFontStyle.CalcHeight(new GUIContent(text), width);
	}

	public static Vector2 CalcSize(string text)
	{
		return CurFontStyle.CalcSize(new GUIContent(text));
	}

	internal static void EndOfFrame()
	{
		if (!WordWrap)
		{
			Log.Error("Word wrap was false at end of frame.");
			WordWrap = true;
		}
		if (Alignment != 0)
		{
			Log.Error(string.Concat("Alignment was ", Alignment, " at end of frame."));
			Alignment = TextAnchor.UpperLeft;
		}
		Font = GameFont.Small;
	}
}
