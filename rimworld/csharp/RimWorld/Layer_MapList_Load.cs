using System;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Layer_MapList_Load : Dialog_MapList
{
	public Layer_MapList_Load()
	{
		interactButLabel = "LoadGameButton".Translate();
	}

	protected override void DoMapEntryInteraction(string mapName)
	{
		Action newEventAction = delegate
		{
			MapInitData.Reset();
			MapInitData.mapToLoad = mapName;
			Application.LoadLevel("Gameplay");
		};
		LongEventHandler.QueueLongEvent(newEventAction, "LoadingLongEvent".Translate());
	}
}
