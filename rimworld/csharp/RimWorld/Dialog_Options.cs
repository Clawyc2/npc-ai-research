using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Dialog_Options : Layer
{
	private static readonly Vector2 WinSize = new Vector2(900f, 700f);

	public Dialog_Options()
	{
		category = LayerCategory.GameDialog;
		closeOnEscapeKey = true;
		doCloseButton = true;
		doCloseX = true;
		absorbAllInput = true;
		forcePause = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		SetCentered(WinSize);
		Rect rect = inRect.AtZero();
		rect.yMax -= 45f;
		Listing_Standard listing_Standard = new Listing_Standard(rect);
		listing_Standard.DoHeading("Audiovisuals".Translate());
		listing_Standard.DoGap();
		listing_Standard.DoGap();
		listing_Standard.DoLabel("GameVolume".Translate());
		Prefs.VolumeGame = listing_Standard.DoSlider(Prefs.VolumeGame, 0f, 1f);
		listing_Standard.DoLabel("MusicVolume".Translate());
		Prefs.VolumeMusic = listing_Standard.DoSlider(Prefs.VolumeMusic, 0f, 1f);
		listing_Standard.DoLabel("GraphicsQuality".Translate());
		if (listing_Standard.DoRadioButton("GraphicsQualityNormal".Translate(), Prefs.GraphicsQualityIndex == 0))
		{
			Prefs.GraphicsQualityIndex = 0;
		}
		if (listing_Standard.DoRadioButton("GraphicsQualityGreat".Translate(), Prefs.GraphicsQualityIndex == 1))
		{
			Prefs.GraphicsQualityIndex = 1;
		}
		bool checkVal = Prefs.CustomCursorEnabled;
		listing_Standard.DoLabelCheckbox("CustomCursor".Translate(), ref checkVal);
		Prefs.CustomCursorEnabled = checkVal;
		listing_Standard.NewColumn();
		listing_Standard.DoHeading("Gameplay".Translate());
		listing_Standard.DoGap();
		listing_Standard.DoGap();
		if (listing_Standard.DoButton("ChooseLanguage".Translate()))
		{
			if (Game.Mode == GameMode.OnMap)
			{
				Messages.Message("ChangeLanguageFromMainMenu".Translate(), MessageSound.Reject);
			}
			else
			{
				List<FloatMenuOption> list = new List<FloatMenuOption>();
				foreach (LoadedLanguage allLoadedLanguage in LanguageDatabase.AllLoadedLanguages)
				{
					LoadedLanguage localLang = allLoadedLanguage;
					list.Add(new FloatMenuOption(localLang.FriendlyName, delegate
					{
						LanguageDatabase.SelectLanguage(localLang);
					}));
				}
				Find.LayerStack.Add(new Layer_FloatMenu(list));
			}
		}
		if (listing_Standard.DoButton("OpenSaveGameDataFolder".Translate()))
		{
			Application.OpenURL(GenFilePaths.SaveDataFolderPath);
		}
		bool checkVal2 = Prefs.AdaptiveTrainingEnabled;
		listing_Standard.DoLabelCheckbox("AdaptiveTutor".Translate(), ref checkVal2);
		Prefs.AdaptiveTrainingEnabled = checkVal2;
		if (listing_Standard.DoButton("ResetAdaptiveTutor".Translate()))
		{
			Messages.Message("AdaptiveTutorIsReset".Translate(), MessageSound.Benefit);
			KnowledgeDatabase.ResetPersistent();
		}
		bool checkVal3 = Prefs.RunInBackground;
		listing_Standard.DoLabelCheckbox("RunInBackground".Translate(), ref checkVal3);
		Prefs.RunInBackground = checkVal3;
		bool checkVal4 = Prefs.EdgeScreenScroll;
		listing_Standard.DoLabelCheckbox("EdgeScreenScroll".Translate(), ref checkVal4);
		Prefs.EdgeScreenScroll = checkVal4;
		bool checkVal5 = Prefs.DevMode;
		listing_Standard.DoLabelCheckbox("DevelopmentMode".Translate(), ref checkVal5);
		Prefs.DevMode = checkVal5;
		if (Prefs.DevMode)
		{
			bool checkVal6 = Prefs.LogDeepProfileData;
			listing_Standard.DoLabelCheckbox("LogDeepProfileData".Translate(), ref checkVal6);
			Prefs.LogDeepProfileData = checkVal6;
		}
		listing_Standard.DoLabel("NamesYouWantToSee".Translate());
		while (Prefs.PreferredNames.Count < 4)
		{
			Prefs.PreferredNames.Add(string.Empty);
		}
		for (int i = 0; i < 4; i++)
		{
			string text = Prefs.PreferredNames[i];
			text = listing_Standard.DoTextField(text);
			Prefs.PreferredNames[i] = text;
		}
		if (Game.Mode == GameMode.OnMap && listing_Standard.DoButton("ChangeStoryteller".Translate()))
		{
			Find.LayerStack.Add(new Dialog_SelectStorytellerInGame());
		}
		listing_Standard.NewColumn();
		listing_Standard.DoHeading("Resolution".Translate());
		listing_Standard.DoGap();
		listing_Standard.DoGap();
		bool checkVal7 = Screen.fullScreen;
		listing_Standard.DoLabelCheckbox("Fullscreen".Translate(), ref checkVal7);
		Screen.fullScreen = checkVal7;
		listing_Standard.DoLabel("CurrentRes".Translate(ResToString(Screen.width, Screen.height)));
		if (listing_Standard.DoButton("ChooseResolution".Translate()))
		{
			Find.LayerStack.Add(new Dialog_ResolutionPicker());
		}
		listing_Standard.NewColumn();
		listing_Standard.DoHeading("Privacy".Translate());
		listing_Standard.DoGap();
		listing_Standard.DoGap();
		listing_Standard.DoLabel("UserName".Translate() + ":");
		Prefs.UserName = listing_Standard.DoTextField(Prefs.UserName);
		listing_Standard.DoGap();
		listing_Standard.DoGap();
		if (listing_Standard.DoImageButton(ButtonTex.Info, 24f, 24f))
		{
			HistoryUploadConfigGetter component = Find.RootRoot.gameObject.GetComponent<HistoryUploadConfigGetter>();
			Find.LayerStack.Add(new Dialog_Message("AboutHistoryUpload".Translate(component.uploadFrequency)));
		}
		if (listing_Standard.DoButton("ChooseHistoryUploadPref".Translate()))
		{
			List<FloatMenuOption> list2 = new List<FloatMenuOption>();
			foreach (int value in Enum.GetValues(typeof(HistoryUploadPref)))
			{
				HistoryUploadPref localPref = (HistoryUploadPref)value;
				list2.Add(new FloatMenuOption(localPref.HumanName(), delegate
				{
					Prefs.HistoryUpload = localPref;
				}));
			}
			Find.LayerStack.Add(new Layer_FloatMenu(list2));
		}
		listing_Standard.DoLabel("CurrentHistoryUploadPref".Translate(Prefs.HistoryUpload.HumanName()));
		listing_Standard.End();
	}

	protected override void OnPreClose()
	{
		base.OnPreClose();
		Prefs.Save();
	}

	public static string ResToString(int width, int height)
	{
		string text = width + "x" + height;
		if (width == 1280 && height == 720)
		{
			text += " (720p)";
		}
		if (width == 1920 && height == 1080)
		{
			text += " (1080p)";
		}
		return text;
	}
}
