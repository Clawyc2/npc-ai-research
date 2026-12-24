using UnityEngine;
using Verse;

namespace RimWorld;

public class Dialog_MapList_Save : Dialog_MapList
{
	protected const float NewSaveNameWidth = 400f;

	protected const float NewSaveHeight = 35f;

	protected const float NewSaveNameButtonSpace = 20f;

	private bool focusedMapNameArea;

	public Dialog_MapList_Save()
	{
		interactButLabel = "OverwriteButton".Translate();
		bottomAreaHeight = 85f;
	}

	protected override void DoMapEntryInteraction(string MapName)
	{
		Find.Map.info.fileName = MapName;
		MapSaver.SaveToFile(Find.Map, Find.Map.info.fileName);
		Messages.Message("SavedAs".Translate(Find.Map.info.fileName));
		Close();
	}

	protected override void DoSpecialSaveLoadGUI(Rect inRect)
	{
		GUI.BeginGroup(inRect);
		bool flag = Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Return;
		float top = inRect.height - 52f;
		Text.Font = GameFont.Small;
		Text.Alignment = TextAnchor.MiddleLeft;
		GUI.SetNextControlName("MapNameField");
		Rect rect = new Rect(5f, top, 400f, 35f);
		string text = Widgets.TextField(rect, Find.Map.info.fileName);
		if (GenText.IsValidFilename(text))
		{
			Find.Map.info.fileName = text;
		}
		if (!focusedMapNameArea)
		{
			GUI.FocusControl("MapNameField");
			focusedMapNameArea = true;
		}
		Rect butRect = new Rect(420f, top, inRect.width - 400f - 20f, 35f);
		if (Widgets.TextButton(butRect, "SaveGameButton".Translate()) || flag)
		{
			if (Find.Map.info.fileName.Length == 0)
			{
				Messages.Message("NeedAName".Translate(), MessageSound.Reject);
			}
			else
			{
				MapSaver.SaveToFile(Find.Map, Find.Map.info.fileName);
				Messages.Message("SavedAs".Translate(Find.Map.info.fileName));
				Close();
			}
		}
		Text.Alignment = TextAnchor.UpperLeft;
		GUI.EndGroup();
	}
}
