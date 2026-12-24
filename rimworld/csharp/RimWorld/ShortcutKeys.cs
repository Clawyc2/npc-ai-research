using UnityEngine;
using Verse;

namespace RimWorld;

public class ShortcutKeys
{
	public void ShortcutKeysOnGUI()
	{
		if (Event.current.type == EventType.KeyDown)
		{
			if (Event.current.keyCode == KeyCode.Period)
			{
				Find.Selector.SelectNextColonist();
				Event.current.Use();
			}
			if (Event.current.keyCode == KeyCode.Comma)
			{
				Find.Selector.SelectPreviousColonist();
				Event.current.Use();
			}
		}
	}
}
