using RimWorld;
using UnityEngine;
using Verse.Sound;

namespace Verse;

public abstract class Layer
{
	protected const float StandardMargin = 18f;

	protected const float ThinMargin = 4f;

	public LayerCategory category;

	protected bool doBackgroundRect = true;

	public bool clearNonEditDialogs;

	public bool forcePause;

	protected bool doCloseX;

	protected bool thinMargin;

	protected bool absorbAllInput;

	protected bool closeOnEscapeKey;

	protected bool doCloseButton;

	public bool exclusive;

	public bool reorderable;

	public SoundDef soundAppear = SoundDef.Named("DialogBoxAppear");

	public SoundDef soundClose = SoundDefOf.Click;

	public Rect winRect = default(Rect);

	protected readonly Vector2 CloseButSize = new Vector2(120f, 40f);

	public Layer()
	{
		if (Game.Mode == GameMode.OnMap)
		{
			if (Find.LayerStack.FloatMenu != null)
			{
				Find.LayerStack.FloatMenu.Close();
			}
			UIPanel selectedDesPanel = Find.UIMapRoot.mainTabsRoot.tabArchitect.selectedDesPanel;
			if (selectedDesPanel != null)
			{
				((UIPanel_Designation)selectedDesPanel).dragger.CancelDrag();
			}
		}
	}

	public virtual void LayerUpdate()
	{
	}

	public virtual void LayerOnGui()
	{
		if (doBackgroundRect)
		{
			Widgets.DrawWindow(winRect);
			if (this is EditWindow && Find.LayerStack.TopLayer == this)
			{
				GUI.color = new Color(1f, 1f, 1f, 0.5f);
				GenUI.DrawBox(winRect, 1);
				GUI.color = Color.white;
			}
		}
		if (doCloseX && Widgets.CloseButtonFor(winRect))
		{
			Close();
		}
		DoWindowContents();
		if (reorderable && Event.current.type == EventType.MouseDown && winRect.Contains(Event.current.mousePosition))
		{
			Find.LayerStack.Notify_Clicked(this);
		}
		if (doCloseButton)
		{
			Text.Font = GameFont.Small;
			float num = winRect.x + winRect.width / 2f;
			Vector2 closeButSize = CloseButSize;
			float left = num - closeButSize.x / 2f;
			float top = winRect.y + winRect.height - 55f;
			Vector2 closeButSize2 = CloseButSize;
			float x = closeButSize2.x;
			Vector2 closeButSize3 = CloseButSize;
			Rect butRect = new Rect(left, top, x, closeButSize3.y);
			if (Widgets.TextButton(butRect, "CloseButton".Translate()))
			{
				Close();
				Event.current.Use();
			}
		}
		if (closeOnEscapeKey && Event.current.type == EventType.KeyDown && (Event.current.keyCode == KeyCode.Escape || Event.current.keyCode == KeyCode.Return))
		{
			Close();
			Event.current.Use();
		}
		if (doBackgroundRect && Event.current.type == EventType.MouseDown && winRect.Contains(Event.current.mousePosition))
		{
			Event.current.Use();
		}
		if (absorbAllInput)
		{
			GenUI.AbsorbAllInput();
		}
	}

	protected virtual void DoWindowContents()
	{
		Rect innerRect = winRect.GetInnerRect((!thinMargin) ? 18f : 4f);
		GUI.BeginGroup(innerRect);
		FillWindow(innerRect.AtZero());
		GUI.EndGroup();
	}

	protected virtual void FillWindow(Rect inRect)
	{
	}

	public void Close()
	{
		OnPreClose();
		Find.LayerStack.Remove(this);
	}

	protected virtual void OnPreClose()
	{
		soundClose.PlayOneShotOnCamera();
	}

	protected void SetCentered(Vector2 screenSize)
	{
		SetCentered(screenSize.x, screenSize.y);
	}

	protected void SetCentered(float width, float height)
	{
		winRect = new Rect((float)(Screen.width / 2) - width / 2f, (float)(Screen.height / 2) - height / 2f, width, height);
	}
}
