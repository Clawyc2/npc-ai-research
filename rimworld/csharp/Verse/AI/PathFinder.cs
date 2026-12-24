using System;
using System.Collections.Generic;
using RimWorld;

namespace Verse.AI;

public static class PathFinder
{
	internal struct PathFinderNodeFast
	{
		public int g;

		public int f;

		public ushort parentX;

		public ushort parentZ;

		public int status;
	}

	internal class ComparePathFindingNodeGrid : IComparer<int>
	{
		private PathFinderNodeFast[] grid;

		public ComparePathFindingNodeGrid(PathFinderNodeFast[] grid)
		{
			this.grid = grid;
		}

		public int Compare(int a, int b)
		{
			if (grid[a].f > grid[b].f)
			{
				return 1;
			}
			if (grid[a].f < grid[b].f)
			{
				return -1;
			}
			return 0;
		}
	}

	private const int DefaultMoveTicksCardinal = 13;

	private const int DefaultMoveTicksDiagonal = 18;

	private const int SearchLimit = 100000;

	private const int HEstimate = 10;

	private static FastPriorityQueue<int> openList = null;

	private static PathFinderNodeFast[] calcGrid = null;

	private static int statusOpenValue = 1;

	private static int statusClosedValue = 2;

	private static int h = 0;

	private static int locIdx = 0;

	private static ushort locX = 0;

	private static ushort locZ = 0;

	private static IntVec3 locIntVec3 = default(IntVec3);

	private static int newLocIdx = 0;

	private static ushort newLocX = 0;

	private static ushort newLocZ = 0;

	private static int closedNodeCounter = 0;

	private static int mapSizePowTwo;

	private static ushort gridSizeX = 0;

	private static ushort gridSizeZ = 0;

	private static ushort gridSizeXMinus1 = 0;

	private static ushort gridSizeZLog2 = 0;

	private static int endLocIdx = 0;

	private static int newG = 0;

	private static int newSquareCost = 0;

	private static int destinationX = -1;

	private static int destinationZ = -1;

	private static PathRequest req = null;

	private static PawnPath newPath = null;

	private static int moveTicksCardinal;

	private static int moveTicksDiagonal;

	private static bool debug_pathFailMessaged = false;

	private static sbyte[,] directionList = new sbyte[8, 2]
	{
		{ 0, -1 },
		{ 1, 0 },
		{ 0, 1 },
		{ -1, 0 },
		{ 1, -1 },
		{ 1, 1 },
		{ -1, 1 },
		{ -1, -1 }
	};

	private static int[] pathGrid;

	private static Thing[] buildingGrid;

	public static void Reinit()
	{
		calcGrid = null;
	}

	private static void InitializeWorkingData()
	{
		mapSizePowTwo = Find.Map.info.PowerOfTwoOverMapSize;
		gridSizeX = (ushort)mapSizePowTwo;
		gridSizeZ = (ushort)mapSizePowTwo;
		gridSizeXMinus1 = (ushort)(gridSizeX - 1);
		gridSizeZLog2 = (ushort)Math.Log((int)gridSizeZ, 2.0);
		if (calcGrid == null || calcGrid.Length != gridSizeX * gridSizeZ)
		{
			calcGrid = new PathFinderNodeFast[gridSizeX * gridSizeZ];
		}
		openList = new FastPriorityQueue<int>(new ComparePathFindingNodeGrid(calcGrid));
	}

	public static PawnPath FindPath(PathRequest newReq)
	{
		if (!newReq.Valid)
		{
			Log.Error("Tried to FindPath with invalid path request " + newReq);
			return PawnPath.NotFound;
		}
		if (calcGrid == null)
		{
			InitializeWorkingData();
		}
		req = newReq;
		if (!req.pawn.CanReach(req.dest, req.pathMode))
		{
			return PawnPath.NotFound;
		}
		destinationX = req.dest.Loc.x;
		destinationZ = req.dest.Loc.z;
		newPath = new PawnPath();
		PathFinder.pathGrid = Find.PathGrid.pathGrid;
		buildingGrid = Find.BuildingGrid.buildingGrid;
		if (req.pawn != null)
		{
			moveTicksCardinal = req.pawn.TicksPerMoveCardinal;
			moveTicksDiagonal = req.pawn.TicksPerMoveDiagonal;
		}
		else
		{
			moveTicksCardinal = 13;
			moveTicksDiagonal = 18;
		}
		statusOpenValue += 2;
		statusClosedValue += 2;
		closedNodeCounter = 0;
		openList.Clear();
		locIdx = (req.start.z << (int)gridSizeZLog2) + req.start.x;
		endLocIdx = (destinationZ << (int)gridSizeZLog2) + destinationX;
		calcGrid[locIdx].g = 0;
		calcGrid[locIdx].f = 0;
		calcGrid[locIdx].parentX = (ushort)req.start.x;
		calcGrid[locIdx].parentZ = (ushort)req.start.z;
		calcGrid[locIdx].status = statusOpenValue;
		PathGrid pathGrid = Find.PathGrid;
		openList.Push(locIdx);
		while (true)
		{
			if (openList.Count <= 0)
			{
				if (!debug_pathFailMessaged)
				{
					Log.Warning(string.Concat(req.pawn.ThingID, " aka ", req.pawn.Label, " pathing from ", req.start, " to ", req.dest, " ran out of squares to process.\nJob:", req.pawn.jobs.curJob, "\nFaction: ", req.pawn.Faction, "\n\nThis will be the last message to avoid spam."));
					debug_pathFailMessaged = true;
				}
				DebugDrawRichData();
				return PawnPath.NotFound;
			}
			locIdx = openList.Pop();
			if (calcGrid[locIdx].status == statusClosedValue)
			{
				continue;
			}
			locX = (ushort)(locIdx & gridSizeXMinus1);
			locZ = (ushort)(locIdx >> (int)gridSizeZLog2);
			locIntVec3.x = locX;
			locIntVec3.z = locZ;
			if (DebugDrawSettings.drawPaths)
			{
				Find.DebugDrawer.FlashCell(locIntVec3, calcGrid[locIdx].g.ToString(), calcGrid[locIdx].g / 20);
			}
			if (locIdx == endLocIdx)
			{
				return FinalizedPath();
			}
			if (req.pathMode == PathMode.Touch)
			{
				if (!req.dest.HasThing)
				{
					if (locIntVec3.AdjacentTo8Way(req.dest.Loc))
					{
						return FinalizedPath();
					}
				}
				else if (locIntVec3.AdjacentTo8WayOrInside(req.dest.Thing))
				{
					return FinalizedPath();
				}
			}
			if (closedNodeCounter > 100000)
			{
				break;
			}
			for (int i = 0; i < 8; i++)
			{
				newLocX = (ushort)(locX + directionList[i, 0]);
				newLocZ = (ushort)(locZ + directionList[i, 1]);
				newLocIdx = (newLocZ << (int)gridSizeZLog2) + newLocX;
				IntVec3 intVec = new IntVec3(newLocX, 0, newLocZ);
				if (newLocX >= Find.Map.Size.x || newLocZ >= Find.Map.Size.z)
				{
					if (DebugDrawSettings.drawPaths)
					{
						Find.DebugDrawer.FlashCell(intVec, "oob", 75);
					}
				}
				else
				{
					if (calcGrid[newLocIdx].status == statusClosedValue)
					{
						continue;
					}
					if (!intVec.Walkable())
					{
						if (DebugDrawSettings.drawPaths)
						{
							Find.DebugDrawer.FlashCell(intVec, "walk", 22);
						}
						continue;
					}
					if (i > 3)
					{
						if (i == 4)
						{
							IntVec3 intVec2 = new IntVec3(locX, 0, locZ - 1);
							if (!pathGrid.Walkable(intVec2))
							{
								if (DebugDrawSettings.drawPaths)
								{
									Find.DebugDrawer.FlashCell(intVec2, "corn", 90);
								}
								continue;
							}
							intVec2 = new IntVec3(locX + 1, 0, locZ);
							if (!pathGrid.Walkable(intVec2))
							{
								if (DebugDrawSettings.drawPaths)
								{
									Find.DebugDrawer.FlashCell(intVec2, "corn", 90);
								}
								continue;
							}
						}
						if (i == 5)
						{
							IntVec3 intVec2 = new IntVec3(locX, 0, locZ + 1);
							if (!pathGrid.Walkable(intVec2))
							{
								if (DebugDrawSettings.drawPaths)
								{
									Find.DebugDrawer.FlashCell(intVec2, "corn", 90);
								}
								continue;
							}
							intVec2 = new IntVec3(locX + 1, 0, locZ);
							if (!pathGrid.Walkable(intVec2))
							{
								if (DebugDrawSettings.drawPaths)
								{
									Find.DebugDrawer.FlashCell(intVec2, "corn", 90);
								}
								continue;
							}
						}
						if (i == 6)
						{
							IntVec3 intVec2 = new IntVec3(locX, 0, locZ + 1);
							if (!pathGrid.Walkable(intVec2))
							{
								if (DebugDrawSettings.drawPaths)
								{
									Find.DebugDrawer.FlashCell(intVec2, "corn", 90);
								}
								continue;
							}
							intVec2 = new IntVec3(locX - 1, 0, locZ);
							if (!pathGrid.Walkable(intVec2))
							{
								if (DebugDrawSettings.drawPaths)
								{
									Find.DebugDrawer.FlashCell(intVec2, "corn", 90);
								}
								continue;
							}
						}
						if (i == 7)
						{
							IntVec3 intVec2 = new IntVec3(locX, 0, locZ - 1);
							if (!pathGrid.Walkable(intVec2))
							{
								if (DebugDrawSettings.drawPaths)
								{
									Find.DebugDrawer.FlashCell(intVec2, "corn", 90);
								}
								continue;
							}
							intVec2 = new IntVec3(locX - 1, 0, locZ);
							if (!pathGrid.Walkable(intVec2))
							{
								if (DebugDrawSettings.drawPaths)
								{
									Find.DebugDrawer.FlashCell(intVec2, "corn", 90);
								}
								continue;
							}
						}
					}
					if (i > 3)
					{
						newSquareCost = moveTicksDiagonal;
					}
					else
					{
						newSquareCost = moveTicksCardinal;
					}
					newSquareCost += PathFinder.pathGrid[newLocIdx];
					Thing thing = buildingGrid[CellIndices.CellToIndex(newLocX, newLocZ)];
					if (thing != null && thing is Building_Door building_Door)
					{
						if (!building_Door.WillOpenFor(req.pawn))
						{
							if (!req.pawn.HostileTo(building_Door))
							{
								if (DebugDrawSettings.drawPaths)
								{
									Find.DebugDrawer.FlashCell(thing.Position, "door", 34);
								}
								continue;
							}
							newSquareCost += req.pathParams.cost_lockedHostileDoor;
						}
						else
						{
							newSquareCost += building_Door.PathCostToOpenNow;
						}
					}
					newG = newSquareCost + calcGrid[locIdx].g;
					if ((calcGrid[newLocIdx].status != statusOpenValue && calcGrid[newLocIdx].status != statusClosedValue) || calcGrid[newLocIdx].g > newG)
					{
						int status = calcGrid[newLocIdx].status;
						calcGrid[newLocIdx].parentX = locX;
						calcGrid[newLocIdx].parentZ = locZ;
						calcGrid[newLocIdx].g = newG;
						calcGrid[newLocIdx].status = statusOpenValue;
						h = 10 * (Math.Abs(newLocX - destinationX) + Math.Abs(newLocZ - destinationZ));
						calcGrid[newLocIdx].f = newG + h;
						if (status != statusOpenValue)
						{
							openList.Push(newLocIdx);
						}
					}
				}
			}
			closedNodeCounter++;
			calcGrid[locIdx].status = statusClosedValue;
		}
		Log.Warning(string.Concat(req.pawn, " pathing from ", req.start, " to ", req.dest, " hit search limit."));
		DebugDrawRichData();
		return PawnPath.NotFound;
	}

	private static PawnPath FinalizedPath()
	{
		IntVec3 position = new IntVec3(locX, 0, locZ);
		PathFinderNode item = default(PathFinderNode);
		while (true)
		{
			PathFinderNodeFast pathFinderNodeFast = calcGrid[(position.z << (int)gridSizeZLog2) + position.x];
			item.ParentPosition = new IntVec3(pathFinderNodeFast.parentX, 0, pathFinderNodeFast.parentZ);
			item.Position = position;
			newPath.nodeList.Add(item);
			if (item.Position == item.ParentPosition)
			{
				break;
			}
			position = item.ParentPosition;
		}
		newPath.cost = calcGrid[locIdx].g;
		newPath.nodeList.Reverse();
		newPath.found = true;
		newPath.pathingPawn = req.pawn;
		return newPath;
	}

	private static void DebugDrawRichData()
	{
		if (DebugDrawSettings.drawPaths)
		{
			while (openList.Count > 0)
			{
				int num = openList.Pop();
				IntVec3 sq = new IntVec3(num & gridSizeXMinus1, 0, num >> (int)gridSizeZLog2);
				Find.DebugDrawer.FlashCell(sq, "open", 0);
			}
		}
	}
}
