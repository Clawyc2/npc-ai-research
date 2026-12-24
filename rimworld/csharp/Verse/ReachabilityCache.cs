using System.Collections.Generic;

namespace Verse;

public class ReachabilityCache
{
	private Dictionary<ulong, bool> cacheDict = new Dictionary<ulong, bool>();

	public int Count => cacheDict.Count;

	public BoolUnknown CachedResultFor(Room A, Room B, RegionTraverseParameters traverseParams)
	{
		if (cacheDict.TryGetValue(UniqueHashFor(A, B, traverseParams), out var value))
		{
			return (!value) ? BoolUnknown.False : BoolUnknown.True;
		}
		return BoolUnknown.Unknown;
	}

	public void AddCachedResult(Room A, Room B, RegionTraverseParameters traverseParams, bool reachable)
	{
		ulong key = UniqueHashFor(A, B, traverseParams);
		if (!cacheDict.ContainsKey(key))
		{
			cacheDict.Add(key, reachable);
		}
	}

	public void Clear()
	{
		cacheDict.Clear();
	}

	private static ulong UniqueHashFor(Room A, Room B, RegionTraverseParameters traverseParams)
	{
		ulong num = (ulong)((traverseParams.pawn == null) ? 0 : traverseParams.pawn.thingIDNumber);
		if (A.roomID < B.roomID)
		{
			return (ulong)(((long)A.roomID << 44) + ((long)B.roomID << 24) + (long)(num << 3)) + (ulong)traverseParams.mode;
		}
		return (ulong)(((long)B.roomID << 44) + ((long)A.roomID << 24) + (long)(num << 3)) + (ulong)traverseParams.mode;
	}
}
