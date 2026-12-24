using RimWorld;
using UnityEngine;
using Verse.Sound;

namespace Verse;

public class Letter : Saveable
{
	public const float DrawWidth = 38f;

	public const float DrawHeight = 30f;

	private const float FallTime = 1f;

	private const float FallDistance = 200f;

	public GameEvent gameEvent;

	public TargetPack lookTarget = TargetPack.Invalid;

	private string message = string.Empty;

	private GameEventType gameEventType;

	public float arrivalTime;

	private static readonly Texture2D LetterIcon = ContentFinder<Texture2D>.Get("UI/Letters/LetterUnopened");

	private static readonly Texture2D FlashTex = ContentFinder<Texture2D>.Get("UI/Letters/LetterFlash");

	private int gameEventIndex = -1;

	private Texture2D CurIcon => LetterIcon;

	public bool Valid
	{
		get
		{
			if (lookTarget.Thing != null && lookTarget.Thing.Destroyed)
			{
				return false;
			}
			return true;
		}
	}

	public string Message
	{
		get
		{
			if (gameEvent != null)
			{
				return gameEvent.text;
			}
			return message;
		}
	}

	public GameEventType GameEventType
	{
		get
		{
			if (gameEvent != null)
			{
				return gameEvent.type;
			}
			return gameEventType;
		}
	}

	public Letter()
	{
	}

	public Letter(int gameEventIndex)
	{
		this.gameEventIndex = gameEventIndex;
		gameEvent = Find.History.GetGameEvent(gameEventIndex);
		if (gameEvent == null)
		{
			Log.Error("Letter has invalid game event index (" + gameEventIndex + ").");
		}
	}

	public Letter(int gameEventIndex, TargetPack lookTarget)
		: this(gameEventIndex)
	{
		this.lookTarget = lookTarget;
	}

	public Letter(string message, GameEventType gameEventType)
	{
		this.message = message;
		this.gameEventType = gameEventType;
	}

	public Letter(string message, GameEventType gameEventType, TargetPack lookTarget)
		: this(message, gameEventType)
	{
		this.lookTarget = lookTarget;
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref gameEventIndex, "gameEventIndex", 0);
		Scribe_Values.LookValue(ref message, "message");
		Scribe_Values.LookValue(ref gameEventType, "gameEventType", GameEventType.Good);
		if (Scribe.mode == LoadSaveMode.Saving && lookTarget.HasThing && lookTarget.Thing.Destroyed)
		{
			lookTarget = new TargetPack(lookTarget.Loc);
		}
		Scribe_TargetPack.LookTargetPack(ref lookTarget, "lookTarget");
		if (Scribe.mode == LoadSaveMode.ResolvingCrossRefs && gameEventIndex >= 0)
		{
			gameEvent = Find.History.GetGameEvent(gameEventIndex);
			if (gameEvent == null)
			{
				Log.Error("Letter has invalid game event index (" + gameEventIndex + ").");
			}
		}
	}

	public void DrawButtonAt(float topY)
	{
		float num = (float)Screen.width - 38f - 12f;
		Rect source = new Rect(num, topY, 38f, 30f);
		Rect rect = new Rect(source);
		float num2 = Time.time - arrivalTime;
		Color color = GameEventType.GetColor();
		if (num2 < 1f)
		{
			rect.y -= (1f - num2) * 200f;
			color.a = num2 / 1f;
		}
		if (!source.Contains(Event.current.mousePosition) && GameEventType == GameEventType.BadUrgent && num2 > 15f && Time.time % 5f < 1f)
		{
			float num3 = (float)Screen.width * 0.06f;
			float num4 = 2f * (Time.time % 1f) - 1f;
			rect.x -= num3 * (1f - num4 * num4);
		}
		if (GameEventType == GameEventType.BadUrgent)
		{
			float num5 = (float)Screen.width * 0.3f * 2f;
			float num6 = Time.time - (arrivalTime + 1f);
			if (num6 > 0f && num6 % 16f < 1f)
			{
				Rect position = new Rect(num - num5, topY - num5, num5 * 2f, num5 * 2f);
				float a = Pulser.PulseBrightness(1f, 1f, num6) * 0.55f;
				Color color2 = new Color(1f, 0f, 0f, a);
				GUI.color = color2;
				GUI.DrawTexture(position, FlashTex);
				GUI.color = Color.white;
			}
		}
		GUI.color = color;
		Widgets.DrawShadowAround(rect);
		GUI.DrawTexture(rect, CurIcon);
		GUI.color = Color.white;
		if (source.Contains(Event.current.mousePosition))
		{
			Text.Font = GameFont.Small;
			Text.Alignment = TextAnchor.UpperLeft;
			float num7 = Text.CalcHeight(Message, 310f);
			num7 += 20f;
			Rect rect2 = new Rect(num - 330f - 10f, topY - num7 / 2f, 330f, num7);
			Widgets.DrawWindow(rect2);
			Rect innerRect = rect2.GetInnerRect(10f);
			GUI.BeginGroup(innerRect);
			Widgets.Label(new Rect(0f, 0f, innerRect.width, innerRect.height), Message);
			GUI.EndGroup();
		}
		if (Event.current.type == EventType.MouseDown && Event.current.button == 1 && source.Contains(Event.current.mousePosition))
		{
			SoundDefOf.Click.PlayOneShotOnCamera();
			Find.LetterStack.RemoveLetter(this);
			Event.current.Use();
			KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.RightClickClearLetter, KnowledgeAmount.SpecificInteraction);
		}
		if (Widgets.InvisibleButton(rect))
		{
			OpenLetter();
			Event.current.Use();
		}
	}

	private void OpenLetter()
	{
		DiaNode diaNode = new DiaNode(Message);
		DiaOption diaOption = new DiaOption("OK".Translate());
		diaOption.action = delegate
		{
			Find.LetterStack.RemoveLetter(this);
		};
		diaOption.resolveTree = true;
		diaNode.options.Add(diaOption);
		if (lookTarget.Valid)
		{
			DiaOption diaOption2 = new DiaOption("JumpToLocation".Translate());
			diaOption2.action = delegate
			{
				Find.CameraMap.JumpTo(lookTarget.Loc);
				Find.LetterStack.RemoveLetter(this);
			};
			diaOption2.resolveTree = true;
			diaNode.options.Add(diaOption2);
		}
		Find.UIMapRoot.layers.Add(new Dialog_NodeTree(diaNode));
	}
}
