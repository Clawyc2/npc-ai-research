using System.Collections.Generic;
using RimWorld;
using UnityEngine;

namespace Verse;

public class ResourceReadout
{
	private const float Pad = 10f;

	public void ResourceReadoutOnGUI()
	{
		if (Find.LayerStack.TopLayer != null && Find.LayerStack.TopLayer is Page_MainMenu)
		{
			return;
		}
		Text.Font = GameFont.Small;
		Rect position = new Rect(8f, 8f, 9999f, 9999f);
		GUI.BeginGroup(position);
		float num = 0f;
		foreach (KeyValuePair<ThingDef, int> allCountedAmount in Find.ResourceCounter.AllCountedAmounts)
		{
			if (allCountedAmount.Value > 0 || allCountedAmount.Key.resourceReadoutAlwaysShow)
			{
				TradeUI.DrawResource(allCountedAmount.Key, num);
				num += 28f;
			}
		}
		GUI.EndGroup();
	}
}
