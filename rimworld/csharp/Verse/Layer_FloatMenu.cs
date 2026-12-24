using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse.Sound;

namespace Verse;

public class Layer_FloatMenu : Layer
{
	private const float ChoiceSpacing = 4f;

	private const float ChoiceLabelLeftMargin = 10f;

	private const float ChoiceMouseOverTextJump = 4f;

	public bool givesColonistOrders;

	private List<FloatMenuOption> options;

	private string title;

	private Vector2 topLeft;

	private int creationFrame;

	private bool needSelection;

	private static readonly Vector2 TitleOffset = new Vector2(30f, -25f);

	private static readonly Texture2D ChoiceBGTexture = ContentFinder<Texture2D>.Get("UI/Widgets/FloatMenuChoiceBG");

	private static readonly Texture2D ChoiceBGTextureDisabled = ContentFinder<Texture2D>.Get("UI/Widgets/FloatMenuChoiceBGDisabled");

	public static readonly Vector2 ChoiceSize = new Vector2(300f, 28f);

	private static readonly Color ChoiceMouseoverColor = new Color(1f, 0.92f, 0.6f);

	public float TotalHeight
	{
		get
		{
			float num = options.Count;
			Vector2 choiceSize = ChoiceSize;
			return num * (choiceSize.y + 4f);
		}
	}

	public Layer_FloatMenu(List<FloatMenuOption> options, bool showAbove = false)
	{
		this.options = options;
		category = LayerCategory.Super;
		clearNonEditDialogs = false;
		doBackgroundRect = false;
		creationFrame = Time.frameCount;
		topLeft = GenUI.AbsMousePosition();
		if (showAbove)
		{
			ref Vector2 reference = ref topLeft;
			float y = reference.y;
			float num = options.Count;
			Vector2 choiceSize = ChoiceSize;
			reference.y = y - num * (choiceSize.y + 4f);
		}
		if (topLeft.y + TotalHeight > (float)Screen.height)
		{
			topLeft.y = (float)Screen.height - TotalHeight;
		}
		float x = topLeft.x;
		Vector2 choiceSize2 = ChoiceSize;
		if (x + choiceSize2.x > (float)Screen.width)
		{
			ref Vector2 reference2 = ref topLeft;
			float num2 = Screen.width;
			Vector2 choiceSize3 = ChoiceSize;
			reference2.x = num2 - choiceSize3.x;
		}
		SoundInfo info = SoundInfo.OnCamera();
		info.SetParameter("NumChoices", options.Count);
		SoundDefOf.FloatMenuOpen.PlayOneShot(info);
		MouseoverSounds.SilenceForNextFrame();
	}

	public Layer_FloatMenu(List<FloatMenuOption> options, string title, bool needSelection = false, bool showAbove = false)
		: this(options, showAbove)
	{
		this.title = title;
		this.needSelection = needSelection;
	}

	public override void LayerOnGui()
	{
		if (needSelection && Find.Selector.SingleSelectedThing == null)
		{
			Close();
			return;
		}
		Vector2 vector = topLeft + new Vector2(4f, 0f);
		Text.Font = GameFont.Small;
		if (!title.NullOrEmpty())
		{
			float x = vector.x;
			Vector2 titleOffset = TitleOffset;
			float left = x + titleOffset.x;
			float y = vector.y;
			Vector2 titleOffset2 = TitleOffset;
			Rect rect = new Rect(left, y + titleOffset2.y, 150f, 23f);
			GUI.DrawTexture(rect, GenUI.TextBGBlack);
			rect.width = 999f;
			rect.x += 15f;
			Text.Alignment = TextAnchor.MiddleLeft;
			Widgets.Label(rect, title);
			Text.Alignment = TextAnchor.UpperLeft;
		}
		foreach (FloatMenuOption item in options.OrderByDescending((FloatMenuOption op) => op.priority))
		{
			float x2 = vector.x;
			float y2 = vector.y;
			Vector2 choiceSize = ChoiceSize;
			float x3 = choiceSize.x;
			Vector2 choiceSize2 = ChoiceSize;
			Rect rect2 = new Rect(x2, y2, x3, choiceSize2.y);
			bool flag = !item.Disabled && rect2.Contains(Event.current.mousePosition);
			Texture2D image = ChoiceBGTexture;
			if (item.Disabled)
			{
				image = ChoiceBGTextureDisabled;
			}
			if (flag)
			{
				GUI.color = ChoiceMouseoverColor;
			}
			GUI.DrawTexture(rect2, image);
			if (!item.Disabled)
			{
				MouseoverSounds.DoRegion(rect2);
			}
			Text.Alignment = TextAnchor.MiddleLeft;
			Rect rect3 = new Rect(rect2);
			rect3.x += 10f;
			if (flag)
			{
				rect3.x += 4f;
			}
			if (item.Disabled)
			{
				GUI.color = new Color(0.7f, 0.7f, 0.7f);
			}
			rect3.width = 999f;
			Widgets.Label(rect3, item.label);
			Text.Alignment = TextAnchor.UpperLeft;
			GUI.color = Color.white;
			if (Widgets.InvisibleButton(rect2))
			{
				item.Chosen(givesColonistOrders);
				Event.current.Use();
				Close();
				return;
			}
			float y3 = vector.y;
			Vector2 choiceSize3 = ChoiceSize;
			vector.y = y3 + (choiceSize3.y + 4f);
		}
		if (Time.frameCount > creationFrame && Event.current.type == EventType.MouseDown && (Event.current.button == 0 || Event.current.button == 1))
		{
			Cancel();
			Event.current.Use();
		}
		GenUI.AbsorbAllInput();
	}

	public void Cancel()
	{
		SoundDefOf.FloatMenuCancel.PlayOneShotOnCamera();
		Close();
	}
}
