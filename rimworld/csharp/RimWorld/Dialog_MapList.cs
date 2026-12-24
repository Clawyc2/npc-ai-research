using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public abstract class Dialog_MapList : Layer
{
	protected const float BoxMargin = 20f;

	protected const float MapEntrySpacing = 8f;

	protected const float MapEntryMargin = 6f;

	protected const float MapNameExtraLeftMargin = 15f;

	protected const float MapDateExtraLeftMargin = 220f;

	protected const float DeleteButtonSpace = 5f;

	protected string interactButLabel = "Error";

	protected float bottomAreaHeight;

	private Vector2 scrollPosition = Vector2.zero;

	private static readonly Color ManualSaveTextColor = new Color(1f, 1f, 0.6f);

	private static readonly Color AutosaveTextColor = new Color(0.75f, 0.75f, 0.75f);

	public Dialog_MapList()
	{
		SetCentered(600f, 700f);
		category = LayerCategory.GameDialog;
		closeOnEscapeKey = true;
		doCloseButton = true;
		doCloseX = true;
		absorbAllInput = true;
		clearNonEditDialogs = true;
		forcePause = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		Vector2 vector = new Vector2(inRect.width - 16f, 48f);
		Vector2 vector2 = new Vector2(100f, vector.y - 12f);
		inRect.height -= 45f;
		List<FileInfo> list = MapFiles.AllMapFiles.ToList();
		float num = vector.y + 8f;
		float height = (float)list.Count * num;
		Rect viewRect = new Rect(0f, 0f, inRect.width - 16f, height);
		Rect outRect = new Rect(inRect.AtZero());
		outRect.height -= bottomAreaHeight;
		scrollPosition = Widgets.BeginScrollView(outRect, scrollPosition, viewRect);
		float num2 = 0f;
		foreach (FileInfo item in list)
		{
			Rect rect = new Rect(0f, num2, vector.x, vector.y);
			Widgets.DrawMenuSection(rect);
			Rect innerRect = rect.GetInnerRect(6f);
			GUI.BeginGroup(innerRect);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item.Name);
			if (MapFiles.IsAutoSave(fileNameWithoutExtension))
			{
				GUI.color = AutosaveTextColor;
			}
			else
			{
				GUI.color = ManualSaveTextColor;
			}
			Rect rect2 = new Rect(15f, 0f, innerRect.width, innerRect.height);
			Text.Alignment = TextAnchor.MiddleLeft;
			Text.Font = GameFont.Small;
			Widgets.Label(rect2, fileNameWithoutExtension);
			GUI.color = Color.white;
			Rect rect3 = new Rect(220f, 0f, innerRect.width, innerRect.height);
			Text.Font = GameFont.Tiny;
			GUI.color = new Color(1f, 1f, 1f, 0.5f);
			Widgets.Label(rect3, item.LastWriteTime.ToString());
			GUI.color = Color.white;
			Text.Alignment = TextAnchor.UpperLeft;
			Text.Font = GameFont.Small;
			float num3 = vector.x - 12f - vector2.x - vector2.y;
			Rect butRect = new Rect(num3, 0f, vector2.x, vector2.y);
			if (Widgets.TextButton(butRect, interactButLabel))
			{
				DoMapEntryInteraction(Path.GetFileNameWithoutExtension(item.Name));
			}
			Rect rect4 = new Rect(num3 + vector2.x + 5f, 0f, vector2.y, vector2.y);
			if (Widgets.ImageButton(rect4, ButtonTex.DeleteX))
			{
				FileInfo localFile = item;
				Find.UIRoot.layers.Add(new Dialog_Confirm("ConfirmDelete".Translate(localFile.Name), delegate
				{
					localFile.Delete();
				}, destructiveAction: true));
			}
			TooltipHandler.TipRegion(rect4, "DeleteThisSavegame".Translate());
			GUI.EndGroup();
			num2 += vector.y + 8f;
		}
		Widgets.EndScrollView();
		DoSpecialSaveLoadGUI(inRect.AtZero());
	}

	protected virtual void DoSpecialSaveLoadGUI(Rect inRect)
	{
	}

	protected abstract void DoMapEntryInteraction(string mapName);
}
