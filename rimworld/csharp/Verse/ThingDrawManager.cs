using System;
using System.Collections.Generic;

namespace Verse;

public class ThingDrawManager
{
	private HashSet<Thing> drawThings = new HashSet<Thing>();

	public void RegisterDrawable(Thing t)
	{
		drawThings.Add(t);
	}

	public void DeRegisterDrawable(Thing t)
	{
		drawThings.Remove(t);
	}

	public void DrawDynamicThings()
	{
		if (!DebugDrawSettings.drawThingsDynamic)
		{
			return;
		}
		bool[] fogGrid = Find.FogGrid.fogGrid;
		IntRect currentViewRect = Find.CameraMap.CurrentViewRect;
		currentViewRect.ClipInsideMap();
		foreach (Thing drawThing in drawThings)
		{
			IntVec3 position = drawThing.Position;
			if (currentViewRect.Contains(position) && (!fogGrid[CellIndices.CellToIndex(position)] || drawThing.def.seeThroughFog))
			{
				try
				{
					drawThing.Draw();
				}
				catch (Exception ex)
				{
					Log.Error(string.Concat("Exception drawing ", drawThing, ": ", ex.ToString()));
				}
			}
		}
	}
}
