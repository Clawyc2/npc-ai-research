using System;
using System.Collections.Generic;
using Verse.AI;

namespace Verse;

public static class Reachability
{
	private static Queue<Region> openQueue = new Queue<Region>();

	private static List<Region> startingRegions = new List<Region>();

	private static List<Region> destRegions = new List<Region>();

	private static uint reachedIndex = 1u;

	private static int numRegionsOpened;

	private static bool working = false;

	private static ReachabilityCache cache = new ReachabilityCache();

	private static PathGrid pathGrid;

	public static void ClearReachabilityCache()
	{
		if (cache.Count > 0)
		{
			cache.Clear();
		}
	}

	private static void InitNewSearch()
	{
		reachedIndex++;
		openQueue.Clear();
		startingRegions.Clear();
		numRegionsOpened = 0;
		working = true;
	}

	private static void QueueNewOpenRegion(Region region)
	{
		if (region.reachedIndex == reachedIndex)
		{
			throw new InvalidOperationException("Region is already reached; you can't open it. Region: " + region.ToString());
		}
		openQueue.Enqueue(region);
		region.reachedIndex = reachedIndex;
		numRegionsOpened++;
	}

	private static uint NewReachedIndex()
	{
		return reachedIndex++;
	}

	private static void FinalizeSearch()
	{
		working = false;
	}

	public static bool CanReach(this Pawn searcher, TargetPack dest, PathMode pathMode)
	{
		return searcher.Position.CanReach(dest, pathMode, RegionTraverseParameters.For(searcher));
	}

	public static bool CanReach(this IntVec3 start, TargetPack dest, PathMode pathMode, RegionTraverseParameters traverseParams)
	{
		if (traverseParams.mode == TraverseMode.PassAnything)
		{
			return true;
		}
		RegionAndRoomUpdater.ResolveRegionAndRoomChanges();
		Pawn pawn = traverseParams.pawn;
		if (pawn != null && pawn.carryHands != null && dest.HasThing && pawn.carryHands.CarriedThing == dest.Thing)
		{
			return true;
		}
		pathGrid = Find.PathGrid;
		RegionGrid regionGrid = Find.RegionGrid;
		if (!start.InBounds() || !dest.Loc.InBounds())
		{
			return false;
		}
		GenPath.ResolvePathMode(ref dest, ref pathMode);
		if (pathMode == PathMode.OnSquare && !dest.Loc.Walkable())
		{
			return false;
		}
		if (working)
		{
			Log.Error("Called ReachableBetween while working.");
			return true;
		}
		InitNewSearch();
		if (pathGrid.WalkableFast(start))
		{
			Region validRegionAt = regionGrid.GetValidRegionAt(start);
			QueueNewOpenRegion(validRegionAt);
			startingRegions.Add(validRegionAt);
		}
		else
		{
			for (int i = 0; i < 8; i++)
			{
				IntVec3 intVec = start + GenAdj.AdjacentSquares[i];
				if (intVec.InBounds() && pathGrid.WalkableFast(intVec))
				{
					Region validRegionAt2 = regionGrid.GetValidRegionAt(intVec);
					if (validRegionAt2.reachedIndex != reachedIndex)
					{
						QueueNewOpenRegion(validRegionAt2);
						startingRegions.Add(validRegionAt2);
					}
				}
			}
			if (openQueue.Count == 0)
			{
				FinalizeSearch();
				return false;
			}
		}
		destRegions.Clear();
		switch (pathMode)
		{
		case PathMode.OnSquare:
		{
			Region validRegionAt4 = regionGrid.GetValidRegionAt(dest.Loc);
			if (validRegionAt4 == null)
			{
				return false;
			}
			if (validRegionAt4.Room == openQueue.Peek().Room)
			{
				FinalizeSearch();
				return true;
			}
			destRegions.Add(validRegionAt4);
			break;
		}
		case PathMode.Touch:
		{
			List<IntVec3> list = GenAdjFast.AdjacentSquares8Way(dest);
			for (int j = 0; j < list.Count; j++)
			{
				IntVec3 intVec2 = list[j];
				if (!intVec2.InBounds())
				{
					continue;
				}
				Region validRegionAt3 = regionGrid.GetValidRegionAt(intVec2);
				if (validRegionAt3 != null && !destRegions.Contains(validRegionAt3))
				{
					if (validRegionAt3.Room == openQueue.Peek().Room)
					{
						FinalizeSearch();
						return true;
					}
					destRegions.Add(validRegionAt3);
				}
			}
			break;
		}
		}
		bool flag = false;
		for (int k = 0; k < startingRegions.Count; k++)
		{
			for (int l = 0; l < destRegions.Count; l++)
			{
				if (destRegions[l] == startingRegions[k])
				{
					FinalizeSearch();
					return true;
				}
				switch (cache.CachedResultFor(startingRegions[k].Room, destRegions[l].Room, traverseParams))
				{
				case BoolUnknown.True:
					FinalizeSearch();
					return true;
				case BoolUnknown.Unknown:
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			FinalizeSearch();
			return false;
		}
		while (openQueue.Count > 0)
		{
			Region region = openQueue.Dequeue();
			for (int m = 0; m < region.links.Count; m++)
			{
				RegionLink regionLink = region.links[m];
				for (int n = 0; n < 2; n++)
				{
					Region region2 = regionLink.regions[n];
					if (region2 == null || region2.reachedIndex == reachedIndex || !region2.Allows(traverseParams))
					{
						continue;
					}
					if (destRegions.Contains(region2))
					{
						for (int num = 0; num < startingRegions.Count; num++)
						{
							cache.AddCachedResult(startingRegions[num].Room, region2.Room, traverseParams, reachable: true);
						}
						FinalizeSearch();
						return true;
					}
					QueueNewOpenRegion(region2);
				}
			}
		}
		for (int num2 = 0; num2 < startingRegions.Count; num2++)
		{
			foreach (Region destRegion in destRegions)
			{
				cache.AddCachedResult(startingRegions[num2].Room, destRegion.Room, traverseParams, reachable: false);
			}
		}
		FinalizeSearch();
		return false;
	}
}
