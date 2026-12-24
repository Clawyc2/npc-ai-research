using UnityEngine;

namespace Verse;

public abstract class ITab
{
	public string labelKey;

	protected Vector2 size;

	public string tutorHighlightTag;

	public virtual bool IsVisible => true;

	protected Thing SelThing => Find.Selector.SingleSelectedThing;

	protected Pawn SelPawn => SelThing as Pawn;

	public void DoTabGui()
	{
		float top = Find.TabInspect.inspectPane.PaneTopY - 30f - size.y;
		Rect rect = new Rect(0f, top, size.x, size.y);
		Widgets.DrawWindow(rect);
		if (Widgets.CloseButtonFor(rect))
		{
			Find.UIMapRoot.mainTabsRoot.tabInspect.inspectPane.CloseOpenTab();
		}
		GUI.BeginGroup(rect);
		FillTab();
		GUI.EndGroup();
		GenUI.AbsorbClicksInRect(rect);
	}

	protected abstract void FillTab();

	public virtual void Opening()
	{
	}

	public virtual void TabTick()
	{
	}

	public virtual void TabUpdate()
	{
	}
}
