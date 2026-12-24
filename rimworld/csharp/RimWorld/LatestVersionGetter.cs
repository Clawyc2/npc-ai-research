using System;
using System.Collections;
using UnityEngine;
using Verse;

namespace RimWorld;

public class LatestVersionGetter : MonoBehaviour
{
	public int latestPublicBuild = -1;

	private WWW www;

	private bool Errored => www.error != null && !(www.error == string.Empty);

	private IEnumerator Start()
	{
		string url = "http://rimworldgame.com/ingame/latest.txt";
		www = new WWW(url);
		yield return www;
		if (Errored)
		{
			Log.Warning("Unable to get latest version information from rimworldgame.com. (" + www.error + ")");
			yield break;
		}
		latestPublicBuild = Convert.ToInt32(www.text.Split('.')[2]);
	}

	public void DrawAt(Rect rect)
	{
		if (Errored)
		{
			GUI.color = new Color(1f, 1f, 1f, 0.5f);
			Widgets.Label(rect, "ErrorGettingVersionInfo".Translate(www.error));
		}
		else if (!www.isDone)
		{
			GUI.color = new Color(1f, 1f, 1f, 0.5f);
			Widgets.Label(rect, "LoadingVersionInfo".Translate());
		}
		else if (latestPublicBuild > VersionControl.version.Build)
		{
			GUI.color = Color.yellow;
			Widgets.Label(rect, "BuildNowAvailable".Translate(www.text));
		}
		else if (latestPublicBuild == VersionControl.version.Build)
		{
			GUI.color = new Color(1f, 1f, 1f, 0.5f);
			Widgets.Label(rect, "BuildUpToDate".Translate());
		}
		else if (latestPublicBuild < VersionControl.version.Build)
		{
			GUI.color = new Color(1f, 1f, 1f, 0.5f);
			Widgets.Label(rect, "BuildUpToDate".Translate());
		}
		GUI.color = Color.white;
	}
}
