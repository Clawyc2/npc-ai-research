using UnityEngine;

namespace Verse;

public static class GenView
{
	private const int ViewRectMargin = 5;

	private static IntRect viewRect;

	public static bool ShouldSpawnMotesAt(this Vector3 loc)
	{
		return loc.ToIntVec3().ShouldSpawnMotesAt();
	}

	public static bool ShouldSpawnMotesAt(this IntVec3 loc)
	{
		if (!loc.InBounds())
		{
			return false;
		}
		viewRect = Find.CameraMap.CurrentViewRect;
		viewRect.Expand(5);
		return viewRect.Contains(loc);
	}

	public static Vector3 RandomPositionOnOrNearScreen()
	{
		viewRect = Find.CameraMap.CurrentViewRect;
		viewRect.Expand(5);
		viewRect.ClipInsideMap();
		return viewRect.RandomVector3;
	}
}
