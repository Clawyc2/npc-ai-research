using UnityEngine;

namespace Verse;

public abstract class MainTab : UIPanel
{
	public void PanelOnGUI()
	{
		PanelOnGUI(new Rect(0f, 0f, 0f, 0f));
	}
}
