using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using Verse;

namespace RimWorld;

public class HistoryUpload
{
	private static string uploadURL = "http://rimworldgame.com/metrics/upload.php";

	public static void CreateDialog(int uploadFrequency)
	{
		Find.UIMapRoot.layers.Add(new Dialog_HistoryUpload(uploadFrequency));
	}

	public static bool CanUploadWithNoDialog()
	{
		HistoryUploadConfigGetter component = Find.RootRoot.gameObject.GetComponent<HistoryUploadConfigGetter>();
		return Prefs.HistoryUpload == HistoryUploadPref.Always && component.shouldUpload;
	}

	public static void TrySaveAndUpload()
	{
		HistoryUploadConfigGetter component = Find.RootRoot.gameObject.GetComponent<HistoryUploadConfigGetter>();
		if (Prefs.HistoryUpload != HistoryUploadPref.Never && component.shouldUpload)
		{
			if (Prefs.HistoryUpload == HistoryUploadPref.Always)
			{
				SaveAndUpload();
			}
			else
			{
				CreateDialog(component.uploadFrequency);
			}
		}
	}

	public static void Tick()
	{
		HistoryUploadConfigGetter component = Find.RootRoot.gameObject.GetComponent<HistoryUploadConfigGetter>();
		if (Find.TickManager.tickCount % (component.uploadFrequency * 20000) == 0 && Find.TickManager.tickCount != 0)
		{
			TrySaveAndUpload();
		}
	}

	public static void SaveAndUpload()
	{
		try
		{
			MapInfo info = Find.Map.info;
			if (!ExternalHistoryUtility.IsValidGameplayID(info.historyGameplayID))
			{
				info.historyGameplayID = ExternalHistoryUtility.GetRandomGameplayID();
				info.historyFirstUploadDate = ExternalHistoryUtility.GetCurrentUploadDate();
				info.historyFirstUploadTime = ExternalHistoryUtility.GetCurrentUploadTime();
			}
			string tempFileName = Path.GetTempFileName();
			SaveToFile(tempFileName);
			Upload(tempFileName);
		}
		catch (Exception ex)
		{
			Log.Warning("Could not save or upload history file: " + ex.Message);
		}
	}

	private static void SaveToFile(string path)
	{
		try
		{
			Scribe.InitWriting(path);
			Scribe.EnterNode("map");
			MapInfo info = Find.Map.info;
			ExternalHistory target = new ExternalHistory();
			target.gameVersion = VersionControl.versionStringFull;
			target.gameplayID = info.historyGameplayID;
			target.userName = Prefs.UserName;
			if (target.userName == null || target.userName.Length == 0)
			{
				target.userName = ExternalHistory.defaultUserName;
			}
			target.storytellerName = Find.Storyteller.def.label;
			target.realWorldDate = DateTime.UtcNow.ToString();
			target.firstUploadDate = info.historyFirstUploadDate;
			target.firstUploadTime = info.historyFirstUploadTime;
			target.devMode = Prefs.DevMode;
			target.history = Find.History;
			Scribe_Deep.LookDeep(ref target, "externalHistory");
			Scribe.ExitNode();
		}
		finally
		{
			Scribe.FinalizeWriting();
			Scribe.mode = LoadSaveMode.Inactive;
		}
	}

	private static void Pack(string from, string to)
	{
	}

	private static IEnumerator UploadCo(string path)
	{
		WWW file = new WWW("file:///" + path);
		yield return file;
		if (file.error != null)
		{
			Log.Warning("Could not open file: " + file.error);
			yield break;
		}
		MapInfo mapInfo = Find.Map.info;
		WWWForm postForm = new WWWForm();
		string userName = Prefs.UserName;
		if (userName == null || userName.Length == 0)
		{
			userName = ExternalHistory.defaultUserName;
		}
		postForm.AddField("userName", userName, Encoding.UTF8);
		postForm.AddField("gameplayID", mapInfo.historyGameplayID, Encoding.UTF8);
		if (Prefs.DevMode)
		{
			postForm.AddField("devMode", "true", Encoding.UTF8);
		}
		postForm.AddField("firstUploadDate", mapInfo.historyFirstUploadDate, Encoding.UTF8);
		postForm.AddField("firstUploadTime", mapInfo.historyFirstUploadTime.ToString(), Encoding.UTF8);
		postForm.AddField("gameDay", (Find.TickManager.tickCount / 20000).ToString(), Encoding.UTF8);
		postForm.AddField("build", VersionControl.version.Build.ToString(), Encoding.UTF8);
		postForm.AddBinaryData("file", file.bytes, mapInfo.historyGameplayID, "text/plain");
		WWW request = new WWW(uploadURL, postForm);
		yield return request;
		if (request.error == null)
		{
			Log.Message("Server response: " + request.text);
		}
		else
		{
			Log.Warning("Could not upload file: " + request.error);
		}
	}

	private static void Upload(string path)
	{
		Log.Message("Uploading file.");
		Find.RootRoot.StartCoroutine(UploadCo(path));
	}
}
