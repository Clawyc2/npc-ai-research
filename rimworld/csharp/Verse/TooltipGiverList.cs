using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public class TooltipGiverList
{
	private List<Thing> givers = new List<Thing>();

	public void RegisterTooltipGiver(Thing t)
	{
		if (!t.def.hasTooltip)
		{
			Log.Warning(string.Concat("Tried to register non tooltip giver ", t, " to give tooltips."));
		}
		else
		{
			givers.Add(t);
		}
	}

	public void DeregisterTooltipGiver(Thing t)
	{
		if (givers.Contains(t))
		{
			givers.Remove(t);
		}
		else
		{
			Log.Warning("Tried to remove non-registered tooltip giver " + t);
		}
	}

	public void DispenseAllThingTooltips()
	{
		if (Event.current.type != EventType.Repaint || Find.UIMapRoot.layers.HasOpenGameDialog)
		{
			return;
		}
		IntRect currentViewRect = Find.CameraMap.CurrentViewRect;
		float num = Find.CameraMap.SquareSize();
		Vector2 vector = new Vector2(num, num);
		Rect rect = new Rect(0f, 0f, vector.x, vector.y);
		int num2 = 0;
		foreach (Thing giver in givers)
		{
			if (currentViewRect.Contains(giver.Position))
			{
				Vector2 vector2 = Find.CameraMap.InvertedWorldToScreenPoint(giver.DrawPos);
				rect.x = vector2.x - vector.x / 2f;
				rect.y = vector2.y - vector.y / 2f;
				if (rect.Contains(Event.current.mousePosition))
				{
					TooltipHandler.TipRegion(rect, giver.GetTooltip());
				}
				num2++;
			}
		}
	}
}
