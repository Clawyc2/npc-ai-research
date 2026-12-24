using UnityEngine;

namespace Verse;

public abstract class UIPanel
{
	public virtual void PanelOnGUI(Rect fillRect)
	{
	}

	public virtual void PanelUpdate()
	{
	}

	public virtual void PanelOpened()
	{
	}

	public virtual void PanelClosing()
	{
	}
}
