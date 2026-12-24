using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Page_SelectWorld : Layer
{
	private const float TitleAreaHeight = 50f;

	private const float BoxMargin = 20f;

	private const float EntrySpacing = 8f;

	private const float EntryMargin = 6f;

	private const float WorldNameExtraLeftMargin = 15f;

	private const float DateExtraLeftMargin = 400f;

	private const float DeleteButtonSpace = 5f;

	private List<FileInfo> worldFiles;

	private Vector2 scrollPosition = Vector2.zero;

	private Vector2 mapEntrySize;

	private Vector2 interactButSize;

	public Page_SelectWorld()
	{
		SetCentered(1020f, 764f);
		category = LayerCategory.GameDialog;
		absorbAllInput = true;
		clearNonEditDialogs = true;
		forcePause = true;
		ScanWorldFiles();
	}

	private void ScanWorldFiles()
	{
		worldFiles = SavedWorldsDatabase.AllWorldFiles.ToList();
	}

	protected override void FillWindow(Rect inRect)
	{
		Text.Font = GameFont.Medium;
		Widgets.Label(new Rect(0f, 0f, 300f, 300f), "SelectWorld".Translate());
		float num = 50f;
		Rect rect = new Rect(0f, num, inRect.width, inRect.height - num - 50f);
		mapEntrySize = new Vector2(rect.width - 16f, 48f);
		interactButSize = new Vector2(100f, mapEntrySize.y - 12f);
		GUI.BeginGroup(rect);
		float num2 = mapEntrySize.y + 8f;
		float height = (float)worldFiles.Count * num2;
		Rect viewRect = new Rect(0f, 0f, rect.width - 16f, height);
		Rect outRect = new Rect(rect.AtZero());
		scrollPosition = Widgets.BeginScrollView(outRect, scrollPosition, viewRect);
		float num3 = 0f;
		foreach (FileInfo worldFile in worldFiles)
		{
			DrawWorldFileEntry(worldFile, num3);
			num3 += mapEntrySize.y + 8f;
		}
		if (worldFiles.Count == 0)
		{
			Rect rect2 = new Rect(0f, num3, mapEntrySize.x, mapEntrySize.y);
			Text.Font = GameFont.Small;
			Widgets.Label(rect2, "NoWorldsFilesFound".Translate());
		}
		Widgets.EndScrollView();
		GUI.EndGroup();
		DialogUtility.DoNextBackButtons(winRect, null, null, delegate
		{
			Find.LayerStack.Add(new Page_SelectStoryteller());
		});
	}

	private void DrawWorldFileEntry(FileInfo worldFile, float curY)
	{
		Rect rect = new Rect(0f, curY, mapEntrySize.x, mapEntrySize.y);
		Widgets.DrawMenuSection(rect);
		Rect innerRect = rect.GetInnerRect(6f);
		GUI.BeginGroup(innerRect);
		Rect rect2 = new Rect(15f, 0f, innerRect.width, innerRect.height);
		Text.Alignment = TextAnchor.MiddleLeft;
		Text.Font = GameFont.Small;
		Widgets.Label(rect2, Path.GetFileNameWithoutExtension(worldFile.Name));
		GUI.color = Color.white;
		Rect rect3 = new Rect(400f, 0f, innerRect.width, innerRect.height);
		Text.Font = GameFont.Tiny;
		GUI.color = new Color(1f, 1f, 1f, 0.5f);
		Widgets.Label(rect3, worldFile.LastWriteTime.ToString());
		GUI.color = Color.white;
		Text.Alignment = TextAnchor.UpperLeft;
		Text.Font = GameFont.Small;
		float num = mapEntrySize.x - 12f - interactButSize.x - interactButSize.y;
		Rect butRect = new Rect(num, 0f, interactButSize.x, interactButSize.y);
		if (Widgets.TextButton(butRect, "WorldChooseButton".Translate()))
		{
			SelectWorldFile(worldFile);
		}
		Rect rect4 = new Rect(num + interactButSize.x + 5f, 0f, interactButSize.y, interactButSize.y);
		if (Widgets.ImageButton(rect4, ButtonTex.DeleteX))
		{
			FileInfo localFile = worldFile;
			Find.UIRoot.layers.Add(new Dialog_Confirm("ConfirmDelete".Translate(localFile.Name), delegate
			{
				localFile.Delete();
				ScanWorldFiles();
			}, destructiveAction: true));
		}
		TooltipHandler.TipRegion(rect4, "DeleteThisSavegame".Translate());
		GUI.EndGroup();
	}

	private void SelectWorldFile(FileInfo worldFile)
	{
		try
		{
			MapInitData.mapWorldCoords = IntVec2.Invalid;
			WorldLoader.LoadWorldFromFile(worldFile.ToString(), finalize: true);
		}
		catch (Exception ex)
		{
			Log.Error("Exception loading world from " + worldFile.Name + ":\n" + ex.ToString());
			Current.World = null;
		}
		if (Current.World != null)
		{
			Find.LayerStack.Add(new Page_SelectLandingSite());
		}
	}
}
