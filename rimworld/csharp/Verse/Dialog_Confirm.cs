using System;
using UnityEngine;

namespace Verse;

public class Dialog_Confirm : Layer
{
	private string text;

	private Action confirmedAction;

	private bool destructiveAction;

	public Dialog_Confirm(string text, Action confirmedAction, bool destructiveAction = false)
	{
		this.text = text;
		this.confirmedAction = confirmedAction;
		this.destructiveAction = destructiveAction;
		SetCentered(500f, 300f);
		category = LayerCategory.GameDialog;
		clearNonEditDialogs = false;
		forcePause = true;
		absorbAllInput = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		Text.Font = GameFont.Small;
		Widgets.Label(new Rect(0f, 0f, inRect.width, inRect.height), text);
		if (destructiveAction)
		{
			GUI.color = Color.red;
		}
		if (Widgets.TextButton(new Rect(0f, inRect.height - 35f, inRect.width / 2f - 20f, 35f), "Confirm".Translate()))
		{
			confirmedAction();
			Close();
		}
		GUI.color = Color.white;
		if (Widgets.TextButton(new Rect(inRect.width / 2f + 20f, inRect.height - 35f, inRect.width / 2f - 20f, 35f), "GoBack".Translate()))
		{
			Close();
		}
	}
}
