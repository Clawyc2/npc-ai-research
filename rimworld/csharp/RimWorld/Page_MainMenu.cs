using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Page_MainMenu : Layer
{
	private const int ButCount = 3;

	private const float GameRectWidth = 200f;

	private const float NewsRectWidth = 350f;

	private const float TitleShift = 50f;

	private static readonly Vector2 PaneSize = new Vector2(450f, 450f);

	protected readonly Vector2 ButSize = new Vector2(180f, 60f);

	private static readonly Texture2D TexTitle = ContentFinder<Texture2D>.Get("UI/HeroArt/GameTitle");

	private static readonly Vector2 TitleSize = new Vector2(1034f, 158f);

	private static readonly Texture2D TexLudeonLogo = ContentFinder<Texture2D>.Get("UI/HeroArt/LudeonLogoSmall");

	private static readonly Vector2 LudeonLogoSize = new Vector2(200f, 58f);

	private static readonly Texture2D IconBlog = ContentFinder<Texture2D>.Get("UI/HeroArt/WebIcons/Blog");

	private static readonly Texture2D IconForums = ContentFinder<Texture2D>.Get("UI/HeroArt/WebIcons/Forums");

	private static readonly Texture2D IconTwitter = ContentFinder<Texture2D>.Get("UI/HeroArt/WebIcons/Twitter");

	private static readonly Texture2D IconBook = ContentFinder<Texture2D>.Get("UI/HeroArt/WebIcons/Book");

	public Page_MainMenu()
	{
		if (!PlayDataLoader.loaded)
		{
			PlayDataLoader.LoadAllPlayData();
		}
		KnowledgeDatabase.Save();
		category = LayerCategory.GameDialog;
		doBackgroundRect = false;
		clearNonEditDialogs = true;
		forcePause = true;
	}

	public override void LayerOnGui()
	{
		base.LayerOnGui();
		VersionControl.DrawVersionInCorner();
	}

	protected override void DoWindowContents()
	{
		float num = Screen.width / 2;
		Vector2 paneSize = PaneSize;
		float left = num - paneSize.x / 2f;
		float num2 = Screen.height / 2;
		Vector2 paneSize2 = PaneSize;
		float top = num2 - paneSize2.y / 2f;
		Vector2 paneSize3 = PaneSize;
		float x = paneSize3.x;
		Vector2 paneSize4 = PaneSize;
		Rect rect = new Rect(left, top, x, paneSize4.y);
		if (Game.Mode == GameMode.Entry)
		{
			rect.y += 50f;
			rect.x = (float)Screen.width - rect.width - 30f;
		}
		else
		{
			if (Game.Mode == GameMode.OnMap && Event.current.type == EventType.KeyDown && (Event.current.keyCode == KeyCode.Escape || Event.current.keyCode == KeyCode.Return))
			{
				Close();
				Event.current.Use();
			}
			Widgets.DrawWindow(rect);
		}
		if (Game.Mode == GameMode.Entry)
		{
			Vector2 titleSize = TitleSize;
			if (titleSize.x > (float)Screen.width)
			{
				titleSize *= (float)Screen.width / titleSize.x;
			}
			titleSize *= 0.7f;
			Rect position = new Rect((float)(Screen.width / 2) - titleSize.x / 2f, rect.y - titleSize.y - 10f, titleSize.x, titleSize.y);
			position.x = (float)Screen.width - titleSize.x - 50f;
			GUI.DrawTexture(position, TexTitle, ScaleMode.StretchToFill, alphaBlend: true);
			GUI.color = new Color(1f, 1f, 1f, 0.5f);
			float num3 = Screen.width - 8;
			Vector2 ludeonLogoSize = LudeonLogoSize;
			float left2 = num3 - ludeonLogoSize.x;
			Vector2 ludeonLogoSize2 = LudeonLogoSize;
			float x2 = ludeonLogoSize2.x;
			Vector2 ludeonLogoSize3 = LudeonLogoSize;
			Rect position2 = new Rect(left2, 8f, x2, ludeonLogoSize3.y);
			GUI.DrawTexture(position2, TexLudeonLogo, ScaleMode.StretchToFill, alphaBlend: true);
			GUI.color = Color.white;
		}
		Rect innerRect = rect.GetInnerRect(17f);
		GUI.BeginGroup(innerRect);
		Rect rect2 = new Rect(0f, 0f, 200f, innerRect.height);
		Rect rect3 = new Rect(rect2.xMax + 17f, 0f, -1f, innerRect.height);
		rect3.xMax = innerRect.width;
		Text.Font = GameFont.Small;
		List<ListableOption> list = new List<ListableOption>();
		ListableOption item;
		if (Game.Mode == GameMode.Entry)
		{
			item = new ListableOption("CreateWorld".Translate(), delegate
			{
				MapInitData.Reset();
				Find.LayerStack.Add(new Page_CreateWorldParams());
			});
			list.Add(item);
			item = new ListableOption("NewColony".Translate(), delegate
			{
				MapInitData.Reset();
				Find.LayerStack.Add(new Page_SelectStoryteller());
			});
			list.Add(item);
		}
		if (Game.Mode == GameMode.OnMap)
		{
			item = new ListableOption("BackToGame".Translate(), delegate
			{
				Close();
			});
			list.Add(item);
			item = new ListableOption("Save".Translate(), delegate
			{
				Find.UIRoot.layers.Add(new Dialog_MapList_Save());
			});
			list.Add(item);
		}
		item = new ListableOption("Load".Translate(), delegate
		{
			Find.UIRoot.layers.Add(new Layer_MapList_Load());
		});
		list.Add(item);
		item = new ListableOption("Options".Translate(), delegate
		{
			Find.UIRoot.layers.Add(new Dialog_Options());
		});
		list.Add(item);
		if (Game.Mode == GameMode.Entry)
		{
			item = new ListableOption("Mods".Translate(), delegate
			{
				Find.UIRoot.layers.Add(new Page_ModsConfig());
			});
			list.Add(item);
			item = new ListableOption("Credits".Translate(), delegate
			{
				Find.UIRoot.layers.Add(new Page_Credits());
			});
			list.Add(item);
		}
		if (Game.Mode == GameMode.OnMap)
		{
			Action action = delegate
			{
				Find.UIRoot.layers.Add(new Dialog_Confirm("ConfirmQuit".Translate(), delegate
				{
					Application.LoadLevel("Entry");
				}, destructiveAction: true));
			};
			item = new ListableOption("QuitToMainMenu".Translate(), action);
			list.Add(item);
			Action action2 = delegate
			{
				Find.UIRoot.layers.Add(new Dialog_Confirm("ConfirmQuit".Translate(), delegate
				{
					Application.Quit();
				}, destructiveAction: true));
			};
			item = new ListableOption("QuitToOS".Translate(), action2);
			list.Add(item);
		}
		else
		{
			item = new ListableOption("QuitToOS".Translate(), delegate
			{
				Application.Quit();
			});
			list.Add(item);
		}
		Rect innerRect2 = rect2.GetInnerRect(17f);
		OptionListingUtility.DrawOptionListing(innerRect2, list);
		Text.Font = GameFont.Small;
		List<ListableOption> list2 = new List<ListableOption>();
		ListableOption item2 = new ListableOption_WebLink("FictionPrimer".Translate(), "https://docs.google.com/document/d/1pIZyKif0bFbBWten4drrm7kfSSfvBoJPgG9-ywfN8j8/pub", IconBlog);
		list2.Add(item2);
		item2 = new ListableOption_WebLink("LudeonBlog".Translate(), "http://ludeon.com/blog", IconBlog);
		list2.Add(item2);
		item2 = new ListableOption_WebLink("Forums".Translate(), "http://ludeon.com/forums", IconForums);
		list2.Add(item2);
		item2 = new ListableOption_WebLink("OfficialWiki".Translate(), "http://rimworldwiki.com", IconBlog);
		list2.Add(item2);
		item2 = new ListableOption_WebLink("TynansTwitter".Translate(), "https://twitter.com/TynanSylvester", IconTwitter);
		list2.Add(item2);
		item2 = new ListableOption_WebLink("TynansDesignBook".Translate(), "http://tynansylvester.com/book", IconBook);
		list2.Add(item2);
		item2 = new ListableOption_WebLink("HelpTranslate".Translate(), "http://ludeon.com/forums/index.php?topic=2933.0", IconForums);
		list2.Add(item2);
		Rect innerRect3 = rect3.GetInnerRect(17f);
		float num4 = OptionListingUtility.DrawOptionListing(innerRect3, list2);
		GUI.BeginGroup(innerRect3);
		if (Game.Mode == GameMode.Entry && Widgets.ImageButton(new Rect(0f, num4 + 10f, 64f, 32f), LanguageDatabase.activeLanguage.icon))
		{
			List<FloatMenuOption> list3 = new List<FloatMenuOption>();
			foreach (LoadedLanguage allLoadedLanguage in LanguageDatabase.AllLoadedLanguages)
			{
				LoadedLanguage localLang = allLoadedLanguage;
				list3.Add(new FloatMenuOption(localLang.FriendlyName, delegate
				{
					LanguageDatabase.SelectLanguage(localLang);
					Prefs.Save();
				}));
			}
			Find.LayerStack.Add(new Layer_FloatMenu(list3));
		}
		GUI.EndGroup();
		GUI.EndGroup();
	}
}
