using UnityEngine;

namespace Verse;

public class WindowResizer
{
	private const float ResizeButtonSize = 24f;

	public Vector2 minWindowSize = new Vector2(150f, 150f);

	private bool isResizing;

	private Rect resizeStart = default(Rect);

	public Rect DoResizeControl(Rect winRect)
	{
		GUI.BeginGroup(winRect);
		Vector2 mousePosition = Event.current.mousePosition;
		Rect butRect = new Rect(winRect.width - 24f, winRect.height - 24f, 24f, 24f);
		if (Event.current.type == EventType.MouseDown && butRect.Contains(mousePosition))
		{
			isResizing = true;
			resizeStart = new Rect(mousePosition.x, mousePosition.y, winRect.width, winRect.height);
		}
		if (isResizing)
		{
			winRect.width = resizeStart.width + (mousePosition.x - resizeStart.x);
			winRect.height = resizeStart.height + (mousePosition.y - resizeStart.y);
			if (winRect.width < minWindowSize.x)
			{
				winRect.width = minWindowSize.x;
			}
			if (winRect.height < minWindowSize.y)
			{
				winRect.height = minWindowSize.y;
			}
			winRect.xMax = Mathf.Min(Screen.width, winRect.xMax);
			winRect.yMax = Mathf.Min(Screen.height, winRect.yMax);
			if (Event.current.type == EventType.MouseUp)
			{
				isResizing = false;
			}
		}
		Widgets.ImageButton(butRect, GenUI.WinExpandWidget);
		GUI.EndGroup();
		return winRect;
	}
}
