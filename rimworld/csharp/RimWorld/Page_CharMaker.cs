using System;
using System.Linq;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimWorld;

public class Page_CharMaker : Layer
{
	private const float TopAreaHeight = 80f;

	private Pawn curPawn;

	private static readonly Vector2 WinSize = new Vector2(1020f, 764f);

	public Page_CharMaker()
	{
		SetCentered(WinSize);
		category = LayerCategory.GameDialog;
		clearNonEditDialogs = true;
		forcePause = true;
		MapInitData.GenerateDefaultColonists();
		curPawn = MapInitData.colonists[0];
	}

	private void RandomizeCurChar()
	{
		do
		{
			curPawn = MapInitData.RegeneratePawn(curPawn);
		}
		while (!MapInitData.AnyoneCanDoBasicWorks());
	}

	protected override void FillWindow(Rect inRect)
	{
		Text.Font = GameFont.Medium;
		Widgets.Label(new Rect(0f, 0f, 300f, 300f), "CreateCharacters".Translate());
		Text.Font = GameFont.Small;
		Rect rect = new Rect(0f, 80f, inRect.width, inRect.height - 60f - 80f);
		Widgets.DrawMenuSection(rect);
		TabDrawer.DrawTabs(rect, MapInitData.colonists.Select((Pawn c) => new TabRecord(c.Label, delegate
		{
			SelectConfig(c);
		}, c == curPawn)));
		Rect innerRect = rect.GetInnerRect(17f);
		GUI.BeginGroup(innerRect);
		PawnCardUtility.DrawPawnCard(curPawn, RandomizeCurChar);
		GUI.EndGroup();
		Action nextAct = delegate
		{
			AcceptanceReport acceptanceReport = CanStart();
			if (acceptanceReport.accepted)
			{
				Action newEventAction = delegate
				{
					MapInitData.startedFromEntry = true;
					Application.LoadLevel("Gameplay");
				};
				LongEventHandler.QueueLongEvent(newEventAction, "GeneratingMap".Translate());
			}
			else
			{
				Messages.Message(acceptanceReport.reasonText);
			}
		};
		DialogUtility.DoNextBackButtons(winRect, "Start".Translate(), nextAct, delegate
		{
			Find.LayerStack.Add(new Page_SelectLandingSite());
		});
	}

	private AcceptanceReport CanStart()
	{
		foreach (Pawn colonist in MapInitData.colonists)
		{
			if (!colonist.Name.Valid)
			{
				return new AcceptanceReport("EveryoneNeedsValidName".Translate());
			}
		}
		return AcceptanceReport.WasAccepted;
	}

	private void SelectConfig(Pawn c)
	{
		if (c != curPawn)
		{
			SoundDefOf.SubmenuSelect.PlayOneShotOnCamera();
			curPawn = c;
		}
	}
}
