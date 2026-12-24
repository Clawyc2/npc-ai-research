using RimWorld;
using UnityEngine;
using Verse.Sound;

namespace Verse;

public class UIEntryRoot : UIRoot
{
	public UI_MenuBackground curPage { get; private set; }

	public UIEntryRoot()
	{
		curPage = new UI_BackgroundMain();
		layers.Add(new Page_MainMenu());
	}

	public override void UIRootOnGUI()
	{
		if (Event.current.type != EventType.Repaint && Event.current.type != EventType.Layout)
		{
			base.UIRootOnGUI();
			curPage.PageOnGUI();
		}
		else
		{
			curPage.PageOnGUI();
			base.UIRootOnGUI();
		}
	}

	public void SetPage(UI_MenuBackground newPage)
	{
		SoundDefOf.PageChange.PlayOneShotOnCamera();
		curPage = newPage;
	}
}
