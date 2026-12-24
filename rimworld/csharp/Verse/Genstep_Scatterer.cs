using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public abstract class Genstep_Scatterer : Genstep
{
	private const int ScatterNearPlayerRadius = 20;

	public int countAtPlayerStart;

	public FloatRange countPer10kCellsRange = FloatRange.zero;

	public float minSpacing = 10f;

	public bool spotMustBeStandable;

	public int minDistToPlayerStart;

	public int minEdgeDist;

	public int extraNoBuildEdgeDist;

	public bool buildableAreaOnly;

	public bool warnOnFail = true;

	[Unsaved]
	protected HashSet<IntVec3> usedSpots = new HashSet<IntVec3>();

	public override void Generate()
	{
		for (int i = 0; i < countAtPlayerStart; i++)
		{
			IntVec3 intVec = GenCellFinder.RandomStandableClosewalkCellNear(MapGenerator.PlayerStartSpot, 20);
			ScatterAt(intVec);
			usedSpots.Add(intVec);
		}
		int num = Mathf.RoundToInt(10000f / countPer10kCellsRange.RandomInRange);
		int num2 = Mathf.RoundToInt((float)Find.Map.Area / (float)num);
		for (int j = 0; j < num2; j++)
		{
			if (!GenCellFinder.TryFindRandomNotEdgeCellWith(5, CanScatterAt, out var loc))
			{
				if (warnOnFail)
				{
					Log.Warning("Scatterer " + ToString() + " could not find square to generate at.");
				}
				break;
			}
			ScatterAt(loc);
			usedSpots.Add(loc);
		}
	}

	protected abstract void ScatterAt(IntVec3 loc);

	protected virtual bool CanScatterAt(IntVec3 loc)
	{
		if (buildableAreaOnly && loc.InNoBuildEdgeArea())
		{
			return false;
		}
		if (extraNoBuildEdgeDist > 0 && loc.CloseToEdge(extraNoBuildEdgeDist + 10))
		{
			return false;
		}
		if (minEdgeDist > 0 && loc.CloseToEdge(minEdgeDist))
		{
			return false;
		}
		foreach (IntVec3 usedSpot in usedSpots)
		{
			if ((usedSpot - loc).LengthHorizontal < minSpacing)
			{
				return false;
			}
		}
		if ((Find.Map.Center - loc).LengthHorizontalSquared < (float)minDistToPlayerStart)
		{
			return false;
		}
		if (spotMustBeStandable && !loc.Standable())
		{
			return false;
		}
		return true;
	}
}
