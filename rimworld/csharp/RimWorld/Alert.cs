using UnityEngine;
using Verse;
using Verse.Sound;
using VerseBase;

namespace RimWorld;

public abstract class Alert
{
	public const float Width = 154f;

	public const float Height = 28f;

	private const float ItemPeekWidth = 30f;

	public const float InfoRectWidth = 330f;

	private const float PulseFreq = 0.5f;

	private const float CriticalPulseAmp = 0.6f;

	public AlertPriority priority;

	protected string baseLabel;

	protected string baseExplanation;

	private int lastActiveFrame = -1;

	private float lastBellTime = -1000f;

	private AlertArrow alertArrow;

	private static readonly SoundDef StartSound = SoundDef.Named("TinyBell");

	private static readonly Texture2D BGTexCritical = MaterialMaker.NewSolidColorTexture(new Color(0.5f, 0f, 0f));

	private static readonly Texture2D BGTexHighlight = GenUI.HighlightTex;

	public bool Active => Report.active;

	public abstract AlertReport Report { get; }

	public virtual string FullLabel => baseLabel;

	public virtual string FullExplanation => baseExplanation;

	private float PulseBrightness => Pulser.PulseBrightness(0.5f, 0.6f);

	public Color ArrowColor
	{
		get
		{
			if (priority == AlertPriority.Critical)
			{
				return Color.Lerp(Color.red, Color.yellow, PulseBrightness);
			}
			return Color.white;
		}
	}

	public Color PulseBGColor
	{
		get
		{
			float pulseBrightness = PulseBrightness;
			return new Color(pulseBrightness, pulseBrightness, pulseBrightness);
		}
	}

	public void Notify_Started()
	{
		if (priority >= AlertPriority.High)
		{
			if (alertArrow == null)
			{
				alertArrow = new AlertArrow(this);
			}
			alertArrow.DoAlertStartEffect();
			if (Time.timeSinceLevelLoad > 1f && Time.realtimeSinceStartup > lastBellTime + 0.5f)
			{
				StartSound.PlayOneShotOnCamera();
				lastBellTime = Time.realtimeSinceStartup;
			}
		}
	}

	public void AlertActiveUpdate()
	{
		if (priority == AlertPriority.Critical)
		{
			if (lastActiveFrame < Time.frameCount - 1)
			{
				Messages.Message("MessageCriticalAlert".Translate(FullLabel), MessageSound.SeriousAlert);
			}
			lastActiveFrame = Time.frameCount;
		}
	}

	public virtual Rect DrawAt(float topY, bool minimized)
	{
		string fullLabel = FullLabel;
		float height = Text.CalcHeight(fullLabel, 154f);
		Rect rect = new Rect((float)Screen.width - 154f, topY, 154f, height);
		if (alertArrow != null)
		{
			alertArrow.AlertArrowOnGUI(rect.x, rect.y);
		}
		Texture2D texture2D = null;
		if (priority == AlertPriority.Critical)
		{
			texture2D = BGTexCritical;
			GUI.color = PulseBGColor;
			GUI.DrawTexture(rect, texture2D);
			GUI.color = Color.white;
		}
		GUI.BeginGroup(rect);
		Text.Font = GameFont.Small;
		Text.Alignment = TextAnchor.MiddleRight;
		Widgets.Label(new Rect(0f, 0f, 148f, rect.height), fullLabel);
		GUI.EndGroup();
		if (rect.Contains(Event.current.mousePosition))
		{
			GUI.DrawTexture(rect, BGTexHighlight);
		}
		if (Report.culprit != null && Widgets.InvisibleButton(rect))
		{
			Find.CameraMap.JumpTo(Report.culprit.Position);
		}
		Text.Alignment = TextAnchor.UpperLeft;
		return rect;
	}

	public void DrawInfoPane()
	{
		KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.ReadingAlerts, KnowledgeAmount.GuiFrame);
		Text.Font = GameFont.Small;
		Text.Alignment = TextAnchor.UpperLeft;
		string text = FullExplanation;
		if (Report.culprit != null)
		{
			text = text + "\n\n(" + "ClickToJumpToProblem".Translate() + ")";
		}
		float num = Text.CalcHeight(text, 310f);
		num += 20f;
		Rect rect = new Rect((float)Screen.width - 154f - 330f - 8f, Event.current.mousePosition.y, 330f, num);
		if (rect.yMax > (float)Screen.height)
		{
			rect.y -= (float)Screen.height - rect.yMax;
		}
		if (rect.y < 0f)
		{
			rect.y = 0f;
		}
		Widgets.DrawWindow(rect);
		Rect innerRect = rect.GetInnerRect(10f);
		GUI.BeginGroup(innerRect);
		Widgets.Label(new Rect(0f, 0f, innerRect.width, innerRect.height), text);
		GUI.EndGroup();
	}
}
