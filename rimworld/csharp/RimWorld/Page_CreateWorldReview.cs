using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Page_CreateWorldReview : Layer
{
	private const float TopAreaHeight = 50f;

	private WorldInterface worldInterface = new WorldInterface();

	private static readonly Vector2 WinSize = new Vector2(1020f, 764f);

	public Page_CreateWorldReview()
	{
		SetCentered(WinSize);
		category = LayerCategory.GameDialog;
		clearNonEditDialogs = true;
		forcePause = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		Text.Font = GameFont.Medium;
		Widgets.Label(new Rect(0f, 0f, 999f, 300f), "ReviewWorld".Translate());
		Text.Font = GameFont.Small;
		Rect mainRect = new Rect(0f, 50f, inRect.width, inRect.height - 60f - 50f);
		worldInterface.Draw(mainRect);
		DialogUtility.DoNextBackButtons(winRect, "WorldSaveAndFinish".Translate(), SaveAndExit, GoBackToParams);
	}

	private void GoBackToParams()
	{
		Current.World = null;
		Find.LayerStack.Add(new Page_CreateWorldParams());
	}

	private void SaveAndExit()
	{
		WorldSaver.SaveToFile(Current.World);
		Current.World = null;
		Find.LayerStack.Add(new Page_MainMenu());
	}
}
