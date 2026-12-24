using RimWorld;
using UnityEngine;
using Verse.Sound;

namespace Verse;

public class TutorNote : TutorItem, Saveable
{
	private const float RectWidth = 500f;

	private const float MinDistFromScreenBottom = 60f;

	private const float FadeInDuration = 0.4f;

	private const float DoneButPad = 8f;

	private const float ExpiryDuration = 2.1f;

	private const float ExpiryFadeTime = 1.1f;

	public ConceptDef concept;

	public int curPage;

	public bool doFadeIn = true;

	private float expiryTime = float.MaxValue;

	private static readonly Vector2 DoneButSize = new Vector2(32f, 32f);

	private static readonly float TextWidth = 480f - DoneButSize.x - 16f;

	public override bool Relevant => true;

	private string CurText => concept.helpTextKeys[curPage].Translate();

	private bool OnLastPage => curPage < concept.helpTextKeys.Count;

	public bool Expiring => expiryTime < float.MaxValue;

	private Rect MainRect
	{
		get
		{
			float num = Mathf.Max(60f, CommandGridDrawer.HeightDrawnRecently + 20f);
			float num2 = Text.CalcHeight(CurText, TextWidth);
			float num3 = num2 + 20f;
			return new Rect((float)(Screen.width / 2) - 250f, (float)Screen.height - num - num3, 500f, num3);
		}
	}

	public TutorNote()
	{
	}

	public TutorNote(ConceptDef concept)
	{
		this.concept = concept;
	}

	public void ExposeData()
	{
		Scribe_Defs.LookDef(ref concept, "concept");
	}

	public void InitiateExpiry()
	{
		if (!Expiring)
		{
			expiryTime = Time.timeSinceLevelLoad + 2.1f;
		}
	}

	public override void TutorItemOnGUI()
	{
		if (Time.timeSinceLevelLoad < 0.01f)
		{
			return;
		}
		TutorUIHighlighter.ActivateConcept(concept);
		Text.Font = GameFont.Small;
		if (doFadeIn)
		{
			float num = (Time.time - Find.TutorNoteManager.activeNoteStartRealTime) / 0.4f;
			if (num > 1f)
			{
				num = 1f;
			}
			GUI.color = new Color(1f, 1f, 1f, num);
		}
		if (Expiring)
		{
			float num2 = expiryTime - Time.timeSinceLevelLoad;
			if (num2 < 1.1f)
			{
				GUI.color = new Color(1f, 1f, 1f, num2 / 1.1f);
			}
		}
		Rect mainRect = MainRect;
		Widgets.DrawWindowTutor(mainRect);
		Rect innerRect = mainRect.GetInnerRect(10f);
		innerRect.width = TextWidth;
		Widgets.Label(innerRect, CurText);
		float num3 = mainRect.x + mainRect.width;
		Vector2 doneButSize = DoneButSize;
		float left = num3 - doneButSize.x - 8f;
		float top = mainRect.y + 8f;
		Vector2 doneButSize2 = DoneButSize;
		float x = doneButSize2.x;
		Vector2 doneButSize3 = DoneButSize;
		Rect butRect = new Rect(left, top, x, doneButSize3.y);
		if (Widgets.ImageButton(tex: (!Expiring) ? ((!OnLastPage) ? ButtonTex.NextBig : ButtonTex.CloseXBig) : Widgets.CheckboxOnTex, butRect: butRect))
		{
			SoundDefOf.Click.PlayOneShotOnCamera();
			NoteDone();
		}
		if (Time.timeSinceLevelLoad > expiryTime)
		{
			NoteDone();
		}
		GenUI.AbsorbClicksInRect(mainRect);
		GUI.color = Color.white;
	}

	private void NoteDone()
	{
		if (!OnLastPage)
		{
			curPage++;
			return;
		}
		KnowledgeAmount know = ((!concept.noteTeaches) ? KnowledgeAmount.NoteClosed : KnowledgeAmount.NoteTaught);
		KnowledgeDatabase.KnowledgeDemonstrated(concept, know);
		Find.TutorNoteManager.activeNote = null;
	}
}
