using System.Collections.Generic;
using RimWorld;
using UnityEngine;

namespace Verse;

public class PrefsData
{
	public float volumeGame = 0.8f;

	public float volumeMusic = 0.4f;

	public bool adaptiveTrainingEnabled = true;

	public bool runInBackground;

	public bool customCursorEnabled = true;

	public bool edgeScreenScroll = true;

	public int graphicsQualityIndex;

	public bool devMode;

	public string langFolderName = "unknown";

	public bool logDeepProfileData;

	public List<string> preferredNames = new List<string>();

	public string userName = "Anonymous";

	public HistoryUploadPref historyUpload;

	public PrefsData()
	{
		if (Debug.isDebugBuild)
		{
			devMode = true;
		}
	}

	public void Apply()
	{
		if (customCursorEnabled)
		{
			CustomCursor.Activate();
		}
		else
		{
			CustomCursor.Deactivate();
		}
		AudioListener.volume = volumeGame;
		Application.runInBackground = runInBackground;
		if (QualitySettings.GetQualityLevel() != graphicsQualityIndex)
		{
			QualitySettings.SetQualityLevel(graphicsQualityIndex, applyExpensiveChanges: true);
		}
	}
}
