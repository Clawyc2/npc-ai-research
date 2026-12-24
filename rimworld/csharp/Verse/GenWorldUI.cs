using UnityEngine;

namespace Verse;

public static class GenWorldUI
{
	public const float NameBGHeight = 12f;

	public const float NameBGExtraWidth = 4f;

	private const float LabelOffsetYStandard = -0.4f;

	public static Vector2 LabelDrawPosFor(Thing thing, float worldOffsetZ)
	{
		Vector3 drawPos = thing.DrawPos;
		drawPos.z += worldOffsetZ;
		Vector2 result = Find.CameraMap.camera.WorldToScreenPoint(drawPos);
		result.y = (float)Screen.height - result.y;
		return result;
	}

	public static void DrawThingLabelStackCount(Thing thing)
	{
		if (Find.CameraMap.CurrentZoom == CameraZoomRange.Closest)
		{
			DrawThingLabelFor(thing, GenString.NumberString(thing.stackCount), new Color(1f, 1f, 1f, 0.75f));
		}
	}

	public static void DrawThingLabelFor(Thing thing, string text, Color textColor)
	{
		DrawThingLabel(LabelDrawPosFor(thing, -0.4f), text, textColor);
	}

	public static void DrawThingLabel(Vector2 screenPos, string text, Color textColor)
	{
		Text.Font = GameFont.Tiny;
		float x = Text.CalcSize(text).x;
		Rect position = new Rect(screenPos.x - x / 2f - 4f, screenPos.y, x + 8f, 12f);
		GUI.DrawTexture(position, GenUI.GrayTextBG);
		GUI.color = textColor;
		Text.Alignment = TextAnchor.UpperCenter;
		Widgets.Label(new Rect(screenPos.x - x / 2f, screenPos.y - 2f, x, 999f), text);
		GUI.color = Color.white;
		Text.Alignment = TextAnchor.UpperLeft;
	}

	public static void DrawText(Vector2 worldPos, string text, Color textColor)
	{
		Vector3 position = new Vector3(worldPos.x, 0f, worldPos.y);
		Vector2 vector = Find.CameraMap.camera.WorldToScreenPoint(position);
		vector.y = (float)Screen.height - vector.y;
		Text.Font = GameFont.Tiny;
		GUI.color = textColor;
		Text.Alignment = TextAnchor.UpperCenter;
		float x = Text.CalcSize(text).x;
		Widgets.Label(new Rect(vector.x - x / 2f, vector.y - 2f, x, 999f), text);
		GUI.color = Color.white;
		Text.Alignment = TextAnchor.UpperLeft;
	}
}
