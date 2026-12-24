using RimWorld;
using UnityEngine;
using VerseBase;

namespace Verse;

public static class LogPane
{
	private const float Yinc = 25f;

	private static bool open = false;

	private static bool forceHidden = false;

	public static LogMessage curMessage = null;

	private static Vector2 scrollPosition = new Vector2(0f, 0f);

	private static float viewHeight;

	private static Texture2D BackgroundTex = MaterialMaker.NewSolidColorTexture(new Color(0.1f, 0.1f, 0.1f, 0.85f));

	private static Texture2D AltMessageTex = MaterialMaker.NewSolidColorTexture(new Color(0.17f, 0.17f, 0.17f, 0.85f));

	private static Texture2D SelectedMessageTex = MaterialMaker.NewSolidColorTexture(new Color(0.25f, 0.25f, 0.17f, 0.85f));

	public static void LogPaneOnGui()
	{
		if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyBinds.toggleLog)
		{
			open = !open;
		}
		if (!open)
		{
			return;
		}
		Rect rect = new Rect(5f, 5f, 600f, 600f);
		if (!forceHidden)
		{
			GUI.DrawTexture(rect, BackgroundTex);
			WidgetRow widgetRow = new WidgetRow(5f, 5f);
			if (widgetRow.DoTextButton("Clear", "Clear all log messages."))
			{
				Log.Clear();
			}
			Rect outRect = new Rect(rect);
			outRect.x += 25f;
			outRect.height -= 25f;
			outRect.yMin += 24f;
			Rect viewRect = new Rect(0f, 0f, 584f, viewHeight + 50f);
			scrollPosition = Widgets.BeginScrollView(outRect, scrollPosition, viewRect);
			float num = 4f;
			Text.Font = GameFont.Tiny;
			bool flag = false;
			foreach (LogMessage message in Log.Messages)
			{
				float num2 = Text.CalcHeight(message.text, viewRect.width - 40f);
				GUI.color = new Color(1f, 1f, 1f, 0.7f);
				Rect rect2 = new Rect(4f, num, 30f, num2);
				Widgets.Label(rect2, GenString.NumberString(message.repeats));
				Rect rect3 = new Rect(30f, num, viewRect.width - 40f, num2);
				if (curMessage == message)
				{
					GUI.DrawTexture(rect3, SelectedMessageTex);
				}
				else if (flag)
				{
					GUI.DrawTexture(rect3, AltMessageTex);
				}
				if (Widgets.InvisibleButton(rect3))
				{
					curMessage = message;
				}
				GUI.color = message.Color;
				Widgets.Label(rect3, message.text);
				num += num2;
				flag = !flag;
			}
			if (Event.current.type == EventType.Layout)
			{
				viewHeight = num;
			}
			Widgets.EndScrollView();
			GUI.color = Color.white;
			Rect butRect = new Rect(rect.xMax - 24f, rect.y, 24f, 24f);
			if (Widgets.ImageButton(butRect, ButtonTex.CloseXSmall))
			{
				open = false;
				Event.current.Use();
			}
			if (Event.current.type == EventType.MouseDown && Event.current.button == 0)
			{
				curMessage = null;
			}
			if (curMessage != null)
			{
				Rect rect4 = new Rect(605f, 5f, 400f, 400f);
				GUI.DrawTexture(rect4, SelectedMessageTex);
				Widgets.Label(rect4.GetInnerRect(5f), curMessage.StackTrace);
			}
		}
		Rect butRect2 = new Rect(rect.xMax - 24f - 100f, rect.y, 100f, 24f);
		Text.Font = GameFont.Tiny;
		if (Widgets.TextButton(butRect2, (!forceHidden) ? "force hide" : "unhide log"))
		{
			forceHidden = !forceHidden;
			Event.current.Use();
		}
	}

	public static void Open()
	{
		open = true;
	}
}
