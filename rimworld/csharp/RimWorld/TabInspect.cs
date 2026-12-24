using UnityEngine;
using Verse;

namespace RimWorld;

public class TabInspect : MainTab
{
	public InspectPane inspectPane = new InspectPane();

	public Selector selector = new Selector();

	public VerbTargeter verbTargeter = new VerbTargeter();

	public override void PanelOpened()
	{
		inspectPane.Reset();
	}

	public override void PanelOnGUI(Rect fillRect)
	{
		inspectPane.InspectPaneOnGUI();
		verbTargeter.TargeterOnGUI();
		selector.SelectorOnGUI();
	}

	public override void PanelUpdate()
	{
		inspectPane.InspectPaneUpdate();
		verbTargeter.TargeterUpdate();
	}
}
