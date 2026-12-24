using UnityEngine;
using Verse;

namespace RimWorld;

public class Page_SelectStoryteller : Layer
{
	public Page_SelectStoryteller()
	{
		SetCentered(1020f, 764f);
		category = LayerCategory.GameDialog;
		absorbAllInput = true;
		clearNonEditDialogs = true;
		forcePause = true;
		MapInitData.ChooseDefaultStoryteller();
		MapInitData.ChooseDefaultChallengeScale();
	}

	protected override void FillWindow(Rect inRect)
	{
		StorytellerUI.DrawStorytellerSelectionInterface(inRect, ref MapInitData.chosenStoryteller, ref MapInitData.challengeScale);
		DialogUtility.DoNextBackButtons(winRect, "Next".Translate(), TryGoNext, delegate
		{
			Find.LayerStack.Add(new Page_MainMenu());
		});
	}

	private void TryGoNext()
	{
		if (MapInitData.challengeScale < 0f)
		{
			Messages.Message("MustChooseChallengeScale".Translate());
		}
		else
		{
			Find.LayerStack.Add(new Page_SelectWorld());
		}
	}
}
