using UnityEngine;

namespace Verse;

public class Dialog_GeneralChoice : Layer
{
	private DialogChoiceConfig config;

	public Dialog_GeneralChoice(DialogChoiceConfig config)
	{
		this.config = config;
		SetCentered(600f, 400f);
		category = LayerCategory.GameDialog;
		absorbAllInput = true;
		forcePause = true;
		if (config.buttonAAction == null)
		{
			config.buttonAText = "OK".Translate();
		}
	}

	protected override void FillWindow(Rect inRect)
	{
		Text.Font = GameFont.Small;
		Widgets.Label(new Rect(0f, 0f, inRect.width, inRect.height), config.text);
		if (config.buttonAText != string.Empty && Widgets.TextButton(new Rect(0f, inRect.height - 35f, inRect.width / 2f - 20f, 35f), config.buttonAText))
		{
			if (config.buttonAAction != null)
			{
				config.buttonAAction();
			}
			Close();
		}
		if (config.buttonBText != string.Empty && Widgets.TextButton(new Rect(inRect.width / 2f + 20f, inRect.height - 35f, inRect.width / 2f - 20f, 35f), config.buttonBText))
		{
			if (config.buttonBAction != null)
			{
				config.buttonBAction();
			}
			Close();
		}
	}
}
