using UnityEngine;

namespace Verse;

public class Layer_TextMessage : Layer
{
	protected string title;

	private string text;

	public Layer_TextMessage(string newTitle, string newText)
	{
		title = newTitle;
		text = newText;
		SetCentered(600f, 400f);
		category = LayerCategory.GameDialog;
		absorbAllInput = true;
		doCloseButton = true;
		closeOnEscapeKey = true;
		clearNonEditDialogs = true;
		forcePause = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		int num = 0;
		if (title != string.Empty)
		{
			Text.Font = GameFont.Medium;
			Widgets.Label(new Rect(0f, num, inRect.width, 60f), title);
			num += 60;
		}
		Text.Font = GameFont.Small;
		Widgets.Label(new Rect(0f, num, inRect.width, inRect.height - (float)num), text);
	}
}
