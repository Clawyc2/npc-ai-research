using System.Collections.Generic;
using RimWorld;
using UnityEngine;

namespace Verse.AI;

public class Pawn_PathFollower : Saveable
{
	private const int MaxMoveTicks = 450;

	private const int MaxCheckAheadNodes = 20;

	private const int ManualDoorInteractTicks = 50;

	protected Pawn pawn;

	private bool moving;

	public IntVec3 nextCell;

	private IntVec3 lastCell;

	public int ticksUntilMove;

	public int totalMoveDuration = 1;

	private TargetPack destination;

	private PathMode pathMode;

	public PawnPath curPath;

	public IntVec3 lastPathedTargetPosition;

	public TargetPack Destination => destination;

	private List<PathFinderNode> Nodes
	{
		get
		{
			if (curPath == null)
			{
				return null;
			}
			return curPath.nodeList;
		}
	}

	public bool Moving => moving;

	public Pawn_PathFollower(Pawn newPawn)
	{
		pawn = newPawn;
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref moving, "moving", defaultValue: true);
		Scribe_Values.LookValue(ref nextCell, "nextSquare");
		Scribe_Values.LookValue(ref ticksUntilMove, "ticksUntilMove", 0);
		Scribe_Values.LookValue(ref totalMoveDuration, "totalMoveDuration", 0);
		Scribe_Values.LookValue(ref pathMode, "pathMode", PathMode.None);
		if (moving)
		{
			if (destination.Thing != null && destination.Thing.Destroyed)
			{
				Log.Error(string.Concat("Saved while ", pawn, " was moving towards destroyed thing ", destination.Thing, " with job ", pawn.jobs.curJob));
			}
			Scribe_TargetPack.LookTargetPack(ref destination, "destination");
		}
		if (Scribe.mode == LoadSaveMode.PostLoadInit)
		{
			if (moving)
			{
				StartPath(destination, pathMode);
			}
			Find.PawnDestinationManager.ReserveDestinationFor(pawn, destination.Loc);
		}
	}

	public void Notify_Teleported_Int()
	{
		StopDead();
		ResetToCurrentPosition();
	}

	public void ResetToCurrentPosition()
	{
		nextCell = pawn.Position;
	}

	public void StartPath(TargetPack dest, PathMode pathMode)
	{
		GenPath.ResolvePathMode(ref dest, ref pathMode);
		if (!pawn.Position.Walkable() && !TryRecoverFromUnwalkablePosition(dest))
		{
			return;
		}
		if (!pawn.Position.CanReach(dest, pathMode, TraverseMode.PassDoors))
		{
			Log.Warning(string.Concat(pawn.ThingID, " (", pawn.Label, ") at ", pawn.Position, " tried to path to unreachable dest ", dest, ". This should have been checked before trying to path. (pathMode=", pathMode, ")"));
			PatherArrived();
			return;
		}
		if (!nextCell.Walkable())
		{
			nextCell = pawn.Position;
		}
		this.pathMode = pathMode;
		destination = dest;
		if (!destination.HasThing && Find.PawnDestinationManager.DestinationReservedFor(pawn) != destination.Loc)
		{
			Find.PawnDestinationManager.UnreserveAllFor(pawn);
		}
		if (AtDestinationPosition())
		{
			PatherArrived();
		}
		else if (pawn.Incapacitated)
		{
			Log.Error(pawn.Label + " tried to path while incapacitated. This should never happen.");
		}
		else if (!moving || curPath == null || !(destination == dest))
		{
			curPath = null;
			moving = true;
		}
	}

	public void StopDead()
	{
		moving = false;
		curPath = null;
		nextCell = pawn.Position;
	}

	public void PatherTick()
	{
		if (ticksUntilMove > 0)
		{
			ticksUntilMove--;
		}
		else if (moving)
		{
			TryEnterNextPathSquare();
		}
	}

	public Thing BuildingBlockingNextPathCell()
	{
		Thing building = nextCell.GetBuilding();
		if (building != null && building.BlocksPawn(pawn))
		{
			return building;
		}
		return null;
	}

	public Building_Door NextCellDoorToOpen()
	{
		if (!pawn.RaceProps.CanUseTechnology)
		{
			return null;
		}
		Building_Door building_Door = Find.ThingGrid.ThingAt<Building_Door>(nextCell);
		if (building_Door != null && !building_Door.DoorPowerOn && !building_Door.isOpen && building_Door.WillOpenFor(pawn))
		{
			return building_Door;
		}
		return null;
	}

	public void PatherDraw()
	{
		if (DebugDrawSettings.drawPaths && curPath != null && Find.Selector.IsSelected(pawn))
		{
			curPath.DrawPath();
		}
	}

	private bool TryRecoverFromUnwalkablePosition(TargetPack originalDest)
	{
		bool flag = false;
		IntVec3[] radialPattern = GenRadial.RadialPattern;
		foreach (IntVec3 intVec in radialPattern)
		{
			if ((pawn.Position + intVec).Walkable())
			{
				IntVec3 intVec2 = pawn.Position + intVec;
				Log.Warning(string.Concat(pawn, " on unwalkable square ", pawn.Position, ". Teleporting to ", intVec2));
				pawn.Position = intVec2;
				moving = false;
				nextCell = pawn.Position;
				StartPath(originalDest, pathMode);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			pawn.Destroy();
			Log.Error(string.Concat(pawn, " on unwalkable square ", pawn.Position, ". Could not find walkable position nearby. Destroyed."));
		}
		return flag;
	}

	private void PatherArrived()
	{
		StopDead();
		if (pawn.jobs.curJob == null)
		{
			Log.Warning(string.Concat(pawn, " got PatherArrived arrived without having a job. Destination=", destination, ", lastSquare=", lastCell, " nextSquare=", nextCell));
		}
		else
		{
			pawn.jobs.curDriver.Notify_PatherArrived();
		}
	}

	private void PatherFailed()
	{
		StopDead();
		pawn.jobs.curDriver.Notify_PatherFailed();
	}

	private void TryEnterNextPathSquare()
	{
		Thing thing = BuildingBlockingNextPathCell();
		if (thing != null)
		{
			if (!pawn.HostileTo(thing))
			{
				PatherFailed();
				return;
			}
			pawn.natives.TryMeleeAttack(thing);
			ticksUntilMove = 5;
			return;
		}
		Building_Door building_Door = NextCellDoorToOpen();
		if (building_Door != null)
		{
			Stance_Cooldown stance_Cooldown = new Stance_Cooldown(50, building_Door);
			stance_Cooldown.neverAimWeapon = true;
			pawn.stances.SetStance(stance_Cooldown);
			building_Door.StartManualOpenBy(pawn);
			return;
		}
		lastCell = pawn.Position;
		pawn.Position = nextCell;
		pawn.filth.Notify_EnteredNewSquare();
		Building_Door building_Door2 = Find.ThingGrid.ThingAt<Building_Door>(lastCell);
		if (building_Door2 != null && !building_Door2.DoorPowerOn && !building_Door2.CloseBlocked && !pawn.HostileTo(building_Door2) && pawn.RaceProps.CanUseTechnology)
		{
			Stance_Cooldown stance_Cooldown2 = new Stance_Cooldown(50, building_Door2);
			stance_Cooldown2.neverAimWeapon = true;
			pawn.stances.SetStance(stance_Cooldown2);
			building_Door2.StartManualCloseBy(pawn);
		}
		else if (!NeedNewPath() || TrySetNewPath())
		{
			if (AtDestinationPosition())
			{
				PatherArrived();
			}
			else if (curPath.nodeList.Count == 0)
			{
				Log.Error(string.Concat(pawn, " ran out of path nodes. Force-arriving."));
				PatherArrived();
			}
			else
			{
				SetupMoveIntoNextSquare();
			}
		}
	}

	private void SetupMoveIntoNextSquare()
	{
		if (curPath.nodeList.Count < 2)
		{
			Log.Warning(string.Concat(pawn, " at ", pawn.Position, " ran out of path nodes while pathing to ", destination, "."));
			PatherFailed();
			return;
		}
		nextCell = curPath.nodeList[1].Position;
		Find.ThingGrid.ThingAt<Building_Door>(nextCell)?.Notify_PawnApproaching(pawn);
		int num = ((nextCell.x != pawn.Position.x && nextCell.z != pawn.Position.z) ? pawn.TicksPerMoveDiagonal : pawn.TicksPerMoveCardinal);
		num += PathGrid.CalculatedCostAt(nextCell, perceived: false);
		if (num > 450)
		{
			num = 450;
		}
		if (!nextCell.Walkable())
		{
			Log.Error(string.Concat(pawn, " entering ", nextCell, " which is unwalkable."));
		}
		if (pawn.jobs.curJob != null)
		{
			switch (pawn.jobs.curJob.moveSpeed)
			{
			case MoveSpeed.Amble:
				num *= 3;
				break;
			case MoveSpeed.Walk:
				num *= 2;
				break;
			case MoveSpeed.Jog:
				num *= 1;
				break;
			case MoveSpeed.Sprint:
				num = Mathf.RoundToInt((float)num * 0.75f);
				break;
			}
		}
		totalMoveDuration = num;
		ticksUntilMove = num;
		Nodes.RemoveAt(0);
	}

	private bool TrySetNewPath()
	{
		PawnPath pawnPath = GenerateNewPath();
		if (!pawnPath.found)
		{
			PatherFailed();
			return false;
		}
		curPath = pawnPath;
		return true;
	}

	private PawnPath GenerateNewPath()
	{
		lastPathedTargetPosition = destination.Loc;
		PathRequest pathRequest = new PathRequest();
		pathRequest.pawn = pawn;
		pathRequest.start = pawn.Position;
		pathRequest.dest = destination;
		pathRequest.pathParams = pawn.PathParams;
		pathRequest.pathMode = pathMode;
		PawnPath pawnPath = PathFinder.FindPath(pathRequest);
		pawnPath.pathingPawn = pawn;
		return pawnPath;
	}

	private bool AtDestinationPosition()
	{
		if (pawn.Position == destination.Loc)
		{
			return true;
		}
		if (pathMode == PathMode.Touch)
		{
			if (!destination.HasThing)
			{
				if (pawn.Position.AdjacentTo8WayOrInside(destination.Loc))
				{
					return true;
				}
			}
			else if (pawn.Position.AdjacentTo8WayOrInside(destination.Thing))
			{
				return true;
			}
		}
		return false;
	}

	private bool NeedNewPath()
	{
		if (curPath == null || !curPath.found || Nodes.Count == 0)
		{
			return true;
		}
		if (lastPathedTargetPosition != destination.Loc)
		{
			float lengthHorizontalSquared = (pawn.Position - destination.Loc).LengthHorizontalSquared;
			float num = ((lengthHorizontalSquared > 900f) ? 10f : ((lengthHorizontalSquared > 289f) ? 5f : ((lengthHorizontalSquared > 100f) ? 3f : ((!(lengthHorizontalSquared > 49f)) ? 0.5f : 2f))));
			if ((lastPathedTargetPosition - destination.Loc).LengthHorizontalSquared > num * num)
			{
				return true;
			}
		}
		for (int i = 0; i < 20 && i < Nodes.Count; i++)
		{
			if (!Nodes[i].Position.Walkable())
			{
				return true;
			}
		}
		return false;
	}
}
