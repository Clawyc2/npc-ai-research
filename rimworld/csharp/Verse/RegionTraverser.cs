using System;
using System.Collections.Generic;
using Verse.AI;

namespace Verse;

public static class RegionTraverser
{
	private class BFSWorker
	{
		private Queue<Region> open = new Queue<Region>();

		private int numRegionsOpened;

		private uint closedIndex = 1u;

		private int closedArrayPos;

		public BFSWorker(int closedArrayPos)
		{
			this.closedArrayPos = closedArrayPos;
		}

		private void QueueNewOpenRegion(Region region)
		{
			if (region.closedIndex[closedArrayPos] == closedIndex)
			{
				throw new InvalidOperationException("Region is already closed; you can't open it. Region: " + region.ToString());
			}
			open.Enqueue(region);
			region.closedIndex[closedArrayPos] = closedIndex;
			numRegionsOpened++;
			region.Debug_Notify_Traversed();
		}

		private void FinalizeSearch()
		{
		}

		public void BreadthFirstTraverseWork(Region root, Predicate<Region> entryCondition, Func<Region, bool> regionProcessor, int maxRegions)
		{
			closedIndex++;
			open.Clear();
			numRegionsOpened = 0;
			QueueNewOpenRegion(root);
			while (open.Count > 0)
			{
				Region region = open.Dequeue();
				if (regionProcessor != null && regionProcessor(region))
				{
					FinalizeSearch();
					return;
				}
				if (numRegionsOpened >= maxRegions)
				{
					FinalizeSearch();
					return;
				}
				for (int i = 0; i < region.links.Count; i++)
				{
					RegionLink regionLink = region.links[i];
					for (int j = 0; j < 2; j++)
					{
						Region region2 = regionLink.regions[j];
						if (region2 != null && region2.closedIndex[closedArrayPos] != closedIndex && (entryCondition == null || entryCondition(region2)))
						{
							QueueNewOpenRegion(region2);
						}
					}
				}
			}
			FinalizeSearch();
		}
	}

	private static Queue<BFSWorker> freeWorkers;

	public static int NumWorkers;

	static RegionTraverser()
	{
		freeWorkers = new Queue<BFSWorker>();
		NumWorkers = 8;
		for (int i = 0; i < NumWorkers; i++)
		{
			freeWorkers.Enqueue(new BFSWorker(i));
		}
	}

	public static Room FloodAndSetRooms(Region root, Room existingRoom)
	{
		Room floodingRoom;
		if (existingRoom == null)
		{
			floodingRoom = Room.MakeNew();
		}
		else
		{
			floodingRoom = existingRoom;
		}
		root.Room = floodingRoom;
		Predicate<Region> entryCondition = (Region r) => r.portal == null && r.Room != floodingRoom;
		Func<Region, bool> regionProcessor = delegate(Region r)
		{
			r.Room = floodingRoom;
			return false;
		};
		BreadthFirstTraverse(root, entryCondition, regionProcessor);
		return floodingRoom;
	}

	public static void FloodAndSetNewRegionIndex(Region root, int newRegionGroupIndex)
	{
		root.newRegionGroupIndex = newRegionGroupIndex;
		if (root.portal == null)
		{
			Predicate<Region> entryCondition = (Region r) => r.portal == null && r.newRegionGroupIndex < 0;
			Func<Region, bool> regionProcessor = delegate(Region r)
			{
				r.newRegionGroupIndex = newRegionGroupIndex;
				return false;
			};
			BreadthFirstTraverse(root, entryCondition, regionProcessor);
		}
	}

	public static Thing FindClosestThing(IntVec3 root, ThingRequest req, PathMode pathMode, RegionTraverseParameters traverseParams, Predicate<Thing> validator, int maxRegions, float maxDistance)
	{
		if (traverseParams.mode == TraverseMode.PassAnything)
		{
			throw new ArgumentException("traverseParams");
		}
		RegionAndRoomUpdater.ResolveRegionAndRoomChanges();
		Region validRegionAt = Find.RegionGrid.GetValidRegionAt(root);
		if (validRegionAt == null)
		{
			return null;
		}
		Predicate<Region> entryCondition = (Region r) => r.Allows(traverseParams);
		Thing closestThing = null;
		float closestDistSquared = 99999f;
		float maxDistSquared = maxDistance * maxDistance;
		List<Thing> thingList = null;
		int thingListCount = 0;
		Thing t;
		float distSquared;
		Func<Region, bool> regionProcessor = delegate(Region r)
		{
			thingList = r.ListerThings.ThingsListMatching(req);
			if (thingList == null)
			{
				return false;
			}
			thingListCount = thingList.Count;
			for (int i = 0; i < thingListCount; i++)
			{
				t = thingList[i];
				if (t.SpawnedInWorld)
				{
					distSquared = (t.Position - root).LengthHorizontalSquared;
					if (distSquared < closestDistSquared && distSquared < maxDistSquared && (validator == null || validator(t)))
					{
						closestDistSquared = distSquared;
						closestThing = t;
					}
				}
			}
			return closestThing != null;
		};
		BreadthFirstTraverse(validRegionAt, entryCondition, regionProcessor, maxRegions);
		return closestThing;
	}

	public static bool WithinRegions(this IntVec3 A, IntVec3 B, int regionLookCount, RegionTraverseParameters traverseParams)
	{
		if (traverseParams.mode == TraverseMode.PassAnything)
		{
			throw new ArgumentException("traverseParams");
		}
		RegionAndRoomUpdater.ResolveRegionAndRoomChanges();
		Region validRegionAt = Find.RegionGrid.GetValidRegionAt(A);
		if (validRegionAt == null)
		{
			return false;
		}
		Region regB = Find.RegionGrid.GetValidRegionAt(B);
		if (regB == null)
		{
			return false;
		}
		if (validRegionAt == regB)
		{
			return true;
		}
		Predicate<Region> entryCondition = (Region r) => r.Allows(traverseParams);
		bool found = false;
		Func<Region, bool> regionProcessor = delegate(Region r)
		{
			if (r == regB)
			{
				found = true;
				return true;
			}
			return false;
		};
		BreadthFirstTraverse(validRegionAt, entryCondition, regionProcessor, regionLookCount);
		return found;
	}

	private static void BreadthFirstTraverse(Region root, Predicate<Region> entryCondition, Func<Region, bool> regionProcessor, int maxRegions = 1000)
	{
		if (freeWorkers.Count == 0)
		{
			Log.Error("No free workers for breadth-first traversal. Keep your stack frame shallower than " + NumWorkers + ".");
			return;
		}
		BFSWorker bFSWorker = freeWorkers.Dequeue();
		bFSWorker.BreadthFirstTraverseWork(root, entryCondition, regionProcessor, maxRegions);
		freeWorkers.Enqueue(bFSWorker);
	}
}
