using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Page_ModsConfig : Layer
{
	private const float TopAreaHeight = 55f;

	private const float ModListAreaWidth = 240f;

	private const float GetModsButHeight = 30f;

	private const float ModsFolderButHeight = 30f;

	private const float ButtonsGap = 4f;

	public InstalledMod selectedMod;

	private Vector2 modListScrollPosition = Vector2.zero;

	private static readonly Vector2 WinSize = new Vector2(900f, 750f);

	public Page_ModsConfig()
	{
		SetCentered(WinSize);
		selectedMod = InstalledModLister.AllInstalledMods.FirstOrDefault();
		category = LayerCategory.GameDialog;
		clearNonEditDialogs = true;
		forcePause = true;
		doCloseButton = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		Text.Font = GameFont.Medium;
		Widgets.Label(new Rect(0f, 0f, 300f, 300f), "Mods".Translate());
		Text.Font = GameFont.Small;
		Rect butRect = new Rect(17f, 72f, 206f, 30f);
		if (Widgets.TextButton(butRect, "GetMods".Translate()))
		{
			Application.OpenURL("http://rimworldgame.com/getmods");
		}
		Rect butRect2 = new Rect(17f, 106f, 206f, 30f);
		if (Widgets.TextButton(butRect2, "OpenModsDataFolder".Translate()))
		{
			Application.OpenURL(GenFilePaths.ModsFolderPath);
		}
		float num = butRect2.yMax + 17f;
		Rect rect = new Rect(0f, num, 240f, inRect.height - 60f - num);
		Widgets.DrawMenuSection(rect);
		float height = InstalledModLister.AllInstalledMods.Count() * 34 + 300;
		Rect rect2 = new Rect(0f, 0f, rect.width - 16f, height);
		modListScrollPosition = Widgets.BeginScrollView(rect, modListScrollPosition, rect2);
		Rect innerRect = rect2.GetInnerRect(17f);
		Listing_Standard listing_Standard = new Listing_Standard(innerRect);
		foreach (InstalledMod allInstalledMod in InstalledModLister.AllInstalledMods)
		{
			bool selected = allInstalledMod == selectedMod;
			bool checkVal = allInstalledMod.Active;
			if (listing_Standard.DoSelectableLabelCheckbox(allInstalledMod.Name, selected, ref checkVal))
			{
				selectedMod = allInstalledMod;
			}
			if (allInstalledMod.Active && !checkVal && allInstalledMod.Name == Mod.CoreModFolderName)
			{
				InstalledMod coreMod = allInstalledMod;
				Find.LayerStack.Add(new Dialog_Confirm("ConfirmDisableCoreMod".Translate(), delegate
				{
					coreMod.Active = false;
				}));
			}
			else
			{
				allInstalledMod.Active = checkVal;
			}
		}
		listing_Standard.End();
		Widgets.EndScrollView();
		Rect rect3 = new Rect(inRect);
		rect3.xMin = rect.xMax;
		rect3.yMin += 55f;
		Rect innerRect2 = rect3.GetInnerRect();
		GUI.BeginGroup(innerRect2);
		if (selectedMod != null)
		{
			Text.Font = GameFont.Medium;
			Rect rect4 = new Rect(0f, 0f, innerRect2.width, 40f);
			Widgets.Label(rect4, selectedMod.Name);
			Rect position = new Rect(0f, rect4.yMax, 0f, 20f);
			if (selectedMod.previewImage != null)
			{
				position.width = selectedMod.previewImage.width;
				position.height = selectedMod.previewImage.height;
				position.x = innerRect2.width / 2f - position.width / 2f;
				GUI.DrawTexture(position, selectedMod.previewImage, ScaleMode.ScaleToFit);
			}
			Text.Font = GameFont.Small;
			float num2 = position.yMax + 15f;
			Rect rect5 = new Rect(0f, num2, innerRect2.width, innerRect2.height - num2);
			string label = "Author".Translate() + ": " + selectedMod.Author + "\n\n" + selectedMod.Description;
			Widgets.Label(rect5, label);
			if (selectedMod.Url != string.Empty)
			{
				float x = Text.CalcSize(selectedMod.Url).x;
				Rect butRect3 = new Rect(rect5);
				butRect3.xMin += butRect3.xMax - x;
				butRect3.height = 25f;
				if (Widgets.TextButtonNaked(butRect3, selectedMod.Url))
				{
					Application.OpenURL(selectedMod.Url);
				}
			}
		}
		GUI.EndGroup();
	}

	protected override void OnPreClose()
	{
		base.OnPreClose();
		ModsConfig.Save();
		PlayDataLoader.ClearAllPlayData();
	}
}
