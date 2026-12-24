using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Dialog_HistoryUpload : Layer
{
	private const float optionHeight = 31f;

	private List<DiaOption> options = new List<DiaOption>();

	private string userName = string.Empty;

	private int uploadFrequency;

	public Dialog_HistoryUpload(int uploadFrequency)
	{
		SetCentered(new Vector2(620f, 480f));
		this.uploadFrequency = uploadFrequency;
		category = LayerCategory.GameDialog;
		forcePause = true;
		absorbAllInput = true;
		closeOnEscapeKey = true;
		doCloseX = true;
		userName = Prefs.UserName;
		DiaOption item = new DiaOption("HistoryUploadYes".Translate())
		{
			action = delegate
			{
				Prefs.HistoryUpload = HistoryUploadPref.Always;
				Prefs.UserName = userName;
				Prefs.Save();
				HistoryUpload.SaveAndUpload();
				Close();
			},
			resolveTree = false
		};
		options.Add(item);
		DiaOption item2 = new DiaOption("HistoryUploadYesOnce".Translate())
		{
			action = delegate
			{
				Prefs.UserName = userName;
				Prefs.Save();
				HistoryUpload.SaveAndUpload();
				Close();
			},
			resolveTree = false
		};
		options.Add(item2);
		DiaOption item3 = new DiaOption("HistoryUploadNo".Translate())
		{
			action = delegate
			{
				Prefs.HistoryUpload = HistoryUploadPref.Never;
				Prefs.Save();
				Close();
			},
			resolveTree = false
		};
		options.Add(item3);
		DiaOption item4 = new DiaOption("HistoryUploadNoOnce".Translate())
		{
			action = delegate
			{
				Close();
			},
			resolveTree = false
		};
		options.Add(item4);
	}

	protected override void FillWindow(Rect inRect)
	{
		Widgets.Label(new Rect(0f, 0f, inRect.width, 220f), new GUIContent("HistoryUploadMessage".Translate(uploadFrequency)));
		Widgets.Label(new Rect(0f, 220f, inRect.width, 30f), new GUIContent("HistoryUploadMessagePlayerName".Translate()));
		userName = Widgets.TextField(new Rect(0f, 260f, 200f, 30f), userName);
		float num = 325f;
		foreach (DiaOption option in options)
		{
			option.OptOnGui(new Rect(15f, num, inRect.width - 30f, 31f));
			num += 31f;
		}
	}
}
