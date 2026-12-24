using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld;

public static class ThingSelectionUtility
{
	public static bool SelectableNow(this Thing t)
	{
		if (!t.def.selectable || !t.SpawnedInWorld)
		{
			return false;
		}
		if (t.def.size.x == 1 && t.def.size.z == 1)
		{
			return !t.Position.Fogged();
		}
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(t))
		{
			if (!item.Fogged())
			{
				return true;
			}
		}
		return false;
	}

	public static IEnumerable<Thing> MultiSelectableThingsInScreenRectDistinct(Rect rect)
	{
		Vector2 screenTL = new Vector2(rect.x, (float)Screen.height - rect.y);
		Vector2 screenBR = new Vector2(rect.x + rect.width, (float)Screen.height - (rect.y + rect.height));
		Vector3 worldTL = Gen.ScreenToWorldPoint(screenTL);
		Vector3 worldBR = Gen.ScreenToWorldPoint(screenBR);
		IntRect worldRect = new IntRect
		{
			minX = Mathf.FloorToInt(worldTL.x),
			minZ = Mathf.FloorToInt(worldBR.z),
			maxX = Mathf.FloorToInt(worldBR.x),
			maxZ = Mathf.FloorToInt(worldTL.z)
		};
		HashSet<Thing> yieldedThings = new HashSet<Thing>();
		foreach (IntVec3 sq in worldRect)
		{
			List<Thing> sqThings = Find.ThingGrid.ThingsListAt(sq);
			if (sqThings == null)
			{
				continue;
			}
			for (int i = 0; i < sqThings.Count; i++)
			{
				Thing t = sqThings[i];
				if (t.SelectableNow() && !t.def.neverMultiSelect && !yieldedThings.Contains(t))
				{
					yield return t;
					yieldedThings.Add(t);
				}
			}
		}
	}
}
