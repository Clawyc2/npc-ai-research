using RimWorld;
using UnityEngine;
using Verse.AI;

namespace Verse;

public static class MapIniterUtility
{
	public static void ReinitStaticMapComponents_PreConstruct()
	{
		CellIndices.Reinit();
	}

	public static void ReinitStaticMapComponents_PostConstruct()
	{
		LinkGrid.Reinit();
		GlowFlooder.Reinit();
		PowerNetManager.Reinit();
		PowerNetGrid.Reinit();
		RegionMaker.Reinit();
		PathFinder.Reinit();
		RegionAndRoomUpdater.Reinit();
		GraphicDatabase_Head.Reinit();
		GraphicDatabase<Graphic>.Reinit();
		RegionLinkDatabase.Reinit();
		MoteCounter.Reinit();
		GatherSpotLister.Reinit();
	}

	public static void FinalizeMapInit()
	{
		Find.PathGrid.RecalculateAllPerceivedPathCosts();
		RegionAndRoomUpdater.RebuildAllRegions();
		PowerNetManager.UpdatePowerNetsAndConnections_First();
		Find.Map.mapDrawer.RegenerateEverythingNow();
		Find.ResearchManager.ReapplyAllMods();
		Find.CameraMap.ResetSize();
		Find.CameraFade.StartFade(Color.black, 0f);
		Find.CameraFade.StartFade(Color.clear, 0.65f);
		Find.ResourceCounter.UpdateResourceCounts();
		MapInitData.Notify_MapInited();
		Map.Initialized = true;
	}
}
