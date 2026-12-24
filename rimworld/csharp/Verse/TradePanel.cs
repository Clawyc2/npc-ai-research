using UnityEngine;

namespace Verse;

public abstract class TradePanel : UIPanel
{
	public string title = "???";

	public abstract void TradePanelOnGUI(Vector2 fillSize);
}
