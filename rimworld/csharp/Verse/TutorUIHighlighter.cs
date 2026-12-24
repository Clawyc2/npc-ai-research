using UnityEngine;

namespace Verse;

public static class TutorUIHighlighter
{
	private const float PulseFrequency = 1.3f;

	private const float PulseAmplitude = 0.7f;

	private static ConceptDef activeConcept = null;

	private static int activateFrame;

	private static readonly Texture2D HighlightAtlas = ContentFinder<Texture2D>.Get("UI/Widgets/TutorHighlightAtlas");

	public static void ResetTag()
	{
		activeConcept = null;
	}

	public static void ActivateConcept(ConceptDef concept)
	{
		if (!concept.highlightTag.NullOrEmpty())
		{
			activeConcept = concept;
			activateFrame = Time.frameCount;
		}
	}

	public static void HighlightOpportunity(string tag, Rect rect)
	{
		if (activeConcept != null && activateFrame < Time.frameCount + 2 && activeConcept.highlightTag == tag && Find.TutorNoteManager.activeNote != null && !Find.TutorNoteManager.activeNote.Expiring)
		{
			Rect innerRect = rect.GetInnerRect(-10f);
			GUI.color = new Color(1f, 1f, 1f, Pulser.PulseBrightness(1.3f, 0.7f));
			Widgets.DrawAtlas(innerRect, HighlightAtlas);
			GUI.color = Color.white;
		}
	}
}
