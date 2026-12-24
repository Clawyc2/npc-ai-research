using UnityEngine;

namespace Verse;

public class Dialog_ResolutionConfirm : Layer
{
	private const float RevertTime = 10f;

	private float startTime;

	private IntVec2 oldRes;

	private float TimeUntilRevert => startTime + 10f - Time.realtimeSinceStartup;

	public Dialog_ResolutionConfirm(IntVec2 oldRes)
	{
		this.oldRes = oldRes;
		startTime = Time.realtimeSinceStartup;
		SetCentered(500f, 300f);
		category = LayerCategory.GameDialog;
		clearNonEditDialogs = false;
		absorbAllInput = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		SetCentered(500f, 300f);
		Text.Font = GameFont.Small;
		string label = "ConfirmResolutionChange".Translate(Mathf.CeilToInt(TimeUntilRevert));
		Widgets.Label(new Rect(0f, 0f, inRect.width, inRect.height), label);
		if (Widgets.TextButton(new Rect(0f, inRect.height - 35f, inRect.width / 2f - 20f, 35f), "ResolutionKeep".Translate()))
		{
			Close();
		}
		if (Widgets.TextButton(new Rect(inRect.width / 2f + 20f, inRect.height - 35f, inRect.width / 2f - 20f, 35f), "ResolutionRevert".Translate()))
		{
			Revert();
			Close();
		}
	}

	private void Revert()
	{
		Screen.SetResolution(oldRes.x, oldRes.z, Screen.fullScreen);
	}

	public override void LayerUpdate()
	{
		if (TimeUntilRevert <= 0f)
		{
			Revert();
			Close();
		}
	}
}
