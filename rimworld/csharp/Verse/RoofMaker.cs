using System.Collections.Generic;
using RimWorld;

namespace Verse;

public static class RoofMaker
{
	private class RunningRoofEffect
	{
		private const int RoofGenDelay = 75;

		private const int TicksBetweenSteps = 3;

		private List<IntVec3> cells;

		public Room room;

		public int startTick;

		private readonly int startingZIntercept;

		private bool completed;

		public bool ShouldRemove => completed || room.Dereferenced;

		public RunningRoofEffect(Room room, List<IntVec3> cells)
		{
			this.room = room;
			this.cells = cells;
			startTick = Find.TickManager.tickCount;
			int num = 99999;
			IntVec3 intVec = default(IntVec3);
			foreach (IntVec3 cell in cells)
			{
				int num2 = cell.x - cell.z;
				if (num2 < num)
				{
					intVec = cell;
					num = num2;
				}
			}
			startingZIntercept = intVec.z - intVec.x;
		}

		public void RoofRequestTick()
		{
			if (!room.Dereferenced)
			{
				int num = (Find.TickManager.tickCount - (startTick + 75)) / 3;
				if (num >= 0 && !DoRoofEffectAlongSlice(startingZIntercept - num))
				{
					Complete();
				}
			}
		}

		public void ForceInstantFinish()
		{
			Complete();
		}

		private void Complete()
		{
			completed = true;
		}

		private bool DoRoofEffectAlongSlice(int sliceZIntercept)
		{
			if (cells.Count == 0)
			{
				Log.Warning("Could not do roof effect: squaresToEffect.Count is zero");
				return false;
			}
			bool result = false;
			foreach (IntVec3 cell in cells)
			{
				if (cell.x == cell.z - sliceZIntercept)
				{
					result = true;
					MoteMaker.PlaceTempRoof(cell);
				}
			}
			return result;
		}
	}

	private const int MaxSquaresToDoRoofMote = 500;

	private static List<RunningRoofEffect> runningEffects = new List<RunningRoofEffect>();

	private static HashSet<IntVec3> cellsToRoof = new HashSet<IntVec3>();

	private static HashSet<IntVec3> innerCells = new HashSet<IntVec3>();

	public static void TryGenerateRoofFor(Room room)
	{
		if (room.TouchesMapEdge || room.RegionCount > 30)
		{
			return;
		}
		ExistingRunningEffectFor(room)?.ForceInstantFinish();
		innerCells.Clear();
		foreach (IntVec3 cell in room.Cells)
		{
			if (!innerCells.Contains(cell))
			{
				innerCells.Add(cell);
			}
			for (int i = 0; i < 8; i++)
			{
				IntVec3 intVec = cell + GenAdj.AdjacentSquares[i];
				if (!intVec.InBounds())
				{
					continue;
				}
				Thing thing = Find.BuildingGrid.BuildingAt(intVec);
				if (thing == null || !thing.def.regionBarrier || (thing.def.size.x <= 1 && thing.def.size.z <= 1))
				{
					continue;
				}
				foreach (IntVec3 item2 in GenAdj.CellsOccupiedBy(thing))
				{
					if (item2.InBounds() && !innerCells.Contains(item2))
					{
						innerCells.Add(item2);
					}
				}
			}
		}
		cellsToRoof.Clear();
		foreach (IntVec3 innerCell in innerCells)
		{
			for (int j = 0; j < 9; j++)
			{
				IntVec3 intVec2 = innerCell + GenAdj.AdjacentSquaresAndInside[j];
				if (intVec2.InBounds() && (j == 8 || intVec2.GetBarrier() != null) && !cellsToRoof.Contains(intVec2))
				{
					cellsToRoof.Add(intVec2);
				}
			}
		}
		List<IntVec3> list = new List<IntVec3>();
		RoofDef named = DefDatabase<RoofDef>.GetNamed("RoofConstructed");
		foreach (IntVec3 item3 in cellsToRoof)
		{
			if (!Find.RoofGrid.Roofed(item3) && !list.Contains(item3) && !Find.NoRoofRegionGrid.Get(item3) && RoofCollapseChecker.IsSupported(item3))
			{
				Find.RoofGrid.SetRoof(item3, named);
				list.Add(item3);
			}
		}
		if (list.Count > 0 && list.Count < 500)
		{
			RunningRoofEffect item = new RunningRoofEffect(room, list);
			runningEffects.Add(item);
		}
	}

	public static void RoofMakerTick()
	{
		for (int i = 0; i < runningEffects.Count; i++)
		{
			runningEffects[i].RoofRequestTick();
		}
		runningEffects.RemoveAll((RunningRoofEffect req) => req.ShouldRemove);
	}

	private static RunningRoofEffect ExistingRunningEffectFor(Room room)
	{
		for (int i = 0; i < runningEffects.Count; i++)
		{
			if (runningEffects[i].room == room)
			{
				return runningEffects[i];
			}
		}
		return null;
	}

	public static void InstantFinishAll()
	{
		foreach (RunningRoofEffect runningEffect in runningEffects)
		{
			runningEffect.ForceInstantFinish();
		}
		runningEffects.Clear();
	}
}
