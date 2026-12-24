using System;
using System.Collections;
using UnityEngine;
using Verse;

namespace RimWorld;

public class HistoryUploadConfigGetter : MonoBehaviour
{
	public bool shouldUpload;

	public int uploadFrequency = 50;

	private string configURL = "http://rimworldgame.com/metrics/config";

	private WWW www;

	private bool Errored => www.error != null && !(www.error == string.Empty);

	private IEnumerator Start()
	{
		www = new WWW(configURL);
		yield return www;
		if (Errored)
		{
			Log.Warning("Unable to get history upload information from rimworldgame.com. (" + www.error + ")");
			yield break;
		}
		string[] words = www.text.Split(null);
		for (int i = 0; i < words.Length; i++)
		{
			if (words[i] == "upload" && i + 1 < words.Length && words[i + 1] == "true")
			{
				shouldUpload = true;
			}
			if (words[i] == "freq" && i + 1 < words.Length)
			{
				uploadFrequency = Convert.ToInt32(words[i + 1]);
			}
		}
	}
}
