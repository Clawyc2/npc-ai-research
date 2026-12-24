using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse.Sound;

namespace Verse;

public class TutorNoteManager : Saveable
{
	private List<TutorPointer> activePointers = new List<TutorPointer>();

	public TutorNote activeNote;

	public float activeNoteStartRealTime = -1f;

	public void ExposeData()
	{
		Scribe_Deep.LookDeep(ref activeNote, "activeNote");
		Scribe_Collections.LookList(ref activePointers, "activePointers", LookMode.Deep);
	}

	public void StartShow(TutorItem item)
	{
		if (!Prefs.AdaptiveTrainingEnabled || !item.Relevant)
		{
			return;
		}
		if (item is TutorPointer item2)
		{
			activePointers.Add(item2);
		}
		if (item is TutorNote tutorNote)
		{
			SoundDefOf.TutorMessageAppear.PlayOneShotOnCamera();
			if (activeNote != null)
			{
				tutorNote.doFadeIn = false;
			}
			activeNote = tutorNote;
			activeNoteStartRealTime = Time.time;
		}
	}

	public void DrawTutorElementsOnMap()
	{
		if (!Prefs.AdaptiveTrainingEnabled)
		{
			activePointers.Clear();
			activeNote = null;
			return;
		}
		activePointers.RemoveAll((TutorPointer po) => !po.Relevant);
		for (int i = 0; i < activePointers.Count; i++)
		{
			activePointers[i].TutorItemOnGUI();
		}
	}

	public void DrawTutorElementsOverGUI()
	{
		TutorUIHighlighter.ResetTag();
		if (activeNote != null)
		{
			if (!activeNote.Relevant)
			{
				activeNote = null;
			}
			else
			{
				activeNote.TutorItemOnGUI();
			}
		}
	}
}
