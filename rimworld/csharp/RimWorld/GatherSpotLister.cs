using System.Collections.Generic;

namespace RimWorld;

public static class GatherSpotLister
{
	public static List<CompGatherSpot> activeSpots = new List<CompGatherSpot>();

	public static void Reinit()
	{
		activeSpots.Clear();
	}

	public static void RegisterActivated(CompGatherSpot spot)
	{
		if (!activeSpots.Contains(spot))
		{
			activeSpots.Add(spot);
		}
	}

	public static void RegisterDeactivated(CompGatherSpot spot)
	{
		if (activeSpots.Contains(spot))
		{
			activeSpots.Remove(spot);
		}
	}
}
