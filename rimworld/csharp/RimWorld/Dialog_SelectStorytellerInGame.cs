using UnityEngine;
using Verse;

namespace RimWorld;

public class Dialog_SelectStorytellerInGame : Layer
{
	public Dialog_SelectStorytellerInGame()
	{
		SetCentered(1020f, 764f);
		category = LayerCategory.GameDialog;
		absorbAllInput = true;
		forcePause = true;
		doCloseButton = true;
		doCloseX = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		StorytellerUI.DrawStorytellerSelectionInterface(inRect, ref Find.Map.storyteller.def, ref Find.Map.storyteller.challengeScale);
	}
}
