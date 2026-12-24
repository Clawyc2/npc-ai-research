using UnityEngine;
using Verse;

namespace RimWorld;

public class OTab_World : OverviewTab
{
	private WorldInterface worldInterface = new WorldInterface();

	public OTab_World()
	{
		title = "WorldTab".Translate();
		order = 700;
	}

	public override void PanelOnGUI(Rect fillRect)
	{
		Rect innerRect = fillRect.GetInnerRect(17f);
		worldInterface.Draw(innerRect);
	}
}
