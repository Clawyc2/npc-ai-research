using UnityEngine;

namespace Verse;

public class Dialog_Message : Layer
{
	private string text;

	public Dialog_Message(string text)
	{
		this.text = text;
		SetCentered(600f, 400f);
		category = LayerCategory.GameDialog;
		absorbAllInput = true;
		forcePause = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		Text.Font = GameFont.Small;
		Widgets.Label(new Rect(0f, 0f, inRect.width, inRect.height), text);
		if (Widgets.TextButton(new Rect(inRect.width / 2f - 80f, inRect.height - 35f, 160f, 35f), "OK".Translate()))
		{
			Close();
		}
	}
}
