using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public static class CommandGridDrawer
{
	private static readonly Vector2 ButSpacing = new Vector2(6f, 14f);

	public static HashSet<KeyCode> drawnHotKeys = new HashSet<KeyCode>();

	private static float heightDrawn = 0f;

	private static int heightDrawnFrame;

	public static float HeightDrawnRecently
	{
		get
		{
			if (Time.frameCount > heightDrawnFrame + 2)
			{
				return 0f;
			}
			return heightDrawn;
		}
	}

	public static void DrawCommandGrid(IEnumerable<Command> commands, float startX, out Command mouseoverCom, out Command clickedCom)
	{
		drawnHotKeys.Clear();
		float num = Screen.width - 140;
		Text.Font = GameFont.Tiny;
		float num2 = Screen.height;
		Vector2 butSpacing = ButSpacing;
		Vector2 loc = new Vector2(startX, num2 - butSpacing.y - 75f);
		mouseoverCom = null;
		clickedCom = null;
		foreach (Command command in commands)
		{
			if (command.Visible)
			{
				heightDrawnFrame = Time.frameCount;
				heightDrawn = (float)Screen.height - loc.y;
				ButtonState buttonState = command.DoButton(loc);
				if (buttonState == ButtonState.Clicked)
				{
					clickedCom = command;
				}
				if (buttonState >= ButtonState.Mouseover)
				{
					mouseoverCom = command;
				}
				float x = loc.x;
				float y = loc.y;
				Vector2 butSpacing2 = ButSpacing;
				Rect rect = new Rect(x, y, 75f, 75f + butSpacing2.y);
				rect = rect.GetInnerRect(-12f);
				GenUI.AbsorbClicksInRect(rect);
				float x2 = loc.x;
				Vector2 butSpacing3 = ButSpacing;
				loc.x = x2 + (75f + butSpacing3.x);
				float num3 = loc.x + 75f;
				Vector2 butSpacing4 = ButSpacing;
				if (num3 + butSpacing4.x > num)
				{
					loc.x = startX;
					float y2 = loc.y;
					Vector2 butSpacing5 = ButSpacing;
					loc.y = y2 - (75f + butSpacing5.x);
				}
			}
		}
	}
}
