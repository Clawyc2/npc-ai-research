using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using Verse.AI;

namespace RimWorld;

public static class RCellFinder
{
	public static IntVec3 RandomPawnEntryCell()
	{
		return GenCellFinder.RandomEdgeCellWith((IntVec3 sq) => sq.Standable() && !Find.RoofGrid.Roofed(sq) && sq.CanReachColony() && sq.GetRoom().TouchesMapEdge);
	}

	public static IntVec3 RandomAnimalSpawnCell_MapGen()
	{
		int numStand = 0;
		int numRoom = 0;
		int numTouch = 0;
		Predicate<IntVec3> validator = delegate(IntVec3 c)
		{
			if (!c.Standable())
			{
				numStand++;
				return false;
			}
			if (c.GetTerrain().avoidWander)
			{
				return false;
			}
			Room room = c.GetRoom();
			if (room == null)
			{
				numRoom++;
				return false;
			}
			if (!room.TouchesMapEdge)
			{
				numTouch++;
				return false;
			}
			return true;
		};
		if (!GenCellFinder.TryGetRandomCellWith(validator, out var foundCell))
		{
			Log.Message(string.Concat("RandomAnimalSpawnCell_MapGen failed: numStand=", numStand, ", numRoom=", numRoom, ", numTouch=", numTouch, ". PlayerStartSpot=", MapGenerator.PlayerStartSpot, ". Returning ", foundCell));
			Log.Message("RandomAnimalSpawnCell_MapGen failed");
		}
		return foundCell;
	}

	public static bool TryFindTravelDestFrom(IntVec3 startSpot, out IntVec3 travelDest)
	{
		travelDest = startSpot;
		bool succeeded = false;
		Predicate<IntVec3> cellValidator = (IntVec3 sq) => startSpot.CanReach(sq, PathMode.OnSquare, RegionTraverseParameters.For(TraverseMode.NoPassDoors)) && !Find.RoofGrid.Roofed(sq);
		if (startSpot.x == 0)
		{
			travelDest = GenCellFinder.RandomEdgeCellWith((IntVec3 sq) => sq.x == Find.Map.Size.x - 1 && cellValidator(sq), out succeeded);
		}
		else if (startSpot.x == Find.Map.Size.x - 1)
		{
			travelDest = GenCellFinder.RandomEdgeCellWith((IntVec3 sq) => sq.x == 0 && cellValidator(sq), out succeeded);
		}
		else if (startSpot.z == 0)
		{
			travelDest = GenCellFinder.RandomEdgeCellWith((IntVec3 sq) => sq.z == Find.Map.Size.z - 1 && cellValidator(sq), out succeeded);
		}
		else if (startSpot.z == Find.Map.Size.z - 1)
		{
			travelDest = GenCellFinder.RandomEdgeCellWith((IntVec3 sq) => sq.z == 0 && cellValidator(sq), out succeeded);
		}
		if (!succeeded)
		{
			travelDest = GenCellFinder.RandomEdgeCellWith((IntVec3 sq) => (sq - startSpot).LengthHorizontalSquared > 10000f && cellValidator(sq), out succeeded);
		}
		if (!succeeded)
		{
			travelDest = GenCellFinder.RandomEdgeCellWith((IntVec3 sq) => (sq - startSpot).LengthHorizontalSquared > 2500f && cellValidator(sq), out succeeded);
		}
		return succeeded;
	}

	public static IntVec3 RandomChillNearColonySpot(IntVec3 originCell)
	{
		Predicate<IntVec3> validator = delegate(IntVec3 c)
		{
			if (!c.Standable())
			{
				return false;
			}
			if (Find.RoofGrid.Roofed(c))
			{
				return false;
			}
			if (!c.CanReachColony())
			{
				return false;
			}
			return originCell.CanReach(c, PathMode.OnSquare, RegionTraverseParameters.For(TraverseMode.PassDoors)) ? true : false;
		};
		for (int i = 0; i < 400; i++)
		{
			Find.ListerBuildings.allBuildingsColonistCombatTargets.TryRandomElement(out var foundItem);
			Thing thing = foundItem;
			if (thing == null && Find.ListerBuildings.allBuildingsColonist.Count > 0)
			{
				thing = Find.ListerBuildings.allBuildingsColonist.RandomElement();
			}
			if (thing == null && Find.ListerPawns.FreeColonistsCount > 0)
			{
				thing = Find.ListerPawns.FreeColonists.RandomElement();
			}
			if (thing == null)
			{
				thing = Find.ListerPawns.ColonistsAndPrisoners.RandomElement();
			}
			if (GenCellFinder.TryFindRandomMapCellNearWith(thing.Position, 12, validator, out var foundSq))
			{
				return foundSq;
			}
		}
		return GenCellFinder.RandomCellWith(validator);
	}

	public static IntVec3 TradeDropSpot()
	{
		IntVec3 center = IntVec3.Invalid;
		ThingDef thingDef = ThingDef.Named("OrbitalTradeBeacon");
		foreach (Building item in Find.ListerBuildings.allBuildingsColonist)
		{
			if (item.def == thingDef && !Find.RoofGrid.Roofed(item.Position))
			{
				center = item.Position;
				break;
			}
		}
		if (center.IsInvalid)
		{
			center = GeneratedTradeDropCenter();
		}
		if (!TryFindDropPodSpotNear(center, out var dropSpot))
		{
			Log.Error("Could find no good trade drop location. Just using a standable square.");
			return GenCellFinder.RandomCellWith((IntVec3 vec) => vec.Standable());
		}
		return dropSpot;
	}

	private static IntVec3 GeneratedTradeDropCenter()
	{
		Predicate<IntVec3> validator = (IntVec3 sq) => sq.Standable() && !Find.ThingGrid.CellContains(sq, EntityCategory.Item) && !Find.ThingGrid.CellContains(sq, EntityCategory.Building) && !Find.RoofGrid.Roofed(sq);
		IntVec3 position = Find.ListerBuildings.allBuildingsColonist.Where((Building b) => b.def == ThingDefOf.CommsConsole).RandomElement().Position;
		int num = 10;
		bool flag;
		IntVec3 foundSq;
		do
		{
			flag = GenCellFinder.TryFindRandomMapCellNearWith(position, num, validator, out foundSq);
			num = Mathf.RoundToInt((float)num * 1.5f);
			if (num > Find.Map.Size.x)
			{
				Log.Warning("Failed to find proper trade drop spot.");
				return GenCellFinder.RandomCellWith(validator);
			}
		}
		while (!flag);
		return foundSq;
	}

	public static IntVec3 RandomDropSpot()
	{
		return GenCellFinder.RandomCellWith((IntVec3 c) => c.Standable() && !c.Roofed() && !c.Fogged());
	}

	public static bool TryFindDropPodSpotNear(IntVec3 center, out IntVec3 dropSpot)
	{
		Predicate<IntVec3> validator = delegate(IntVec3 sq)
		{
			if (!sq.InBounds() || !sq.Standable() || Find.RoofGrid.Roofed(sq) || (center.Walkable() && !center.CanReach(sq, PathMode.OnSquare, RegionTraverseParameters.For(TraverseMode.PassDoors))))
			{
				return false;
			}
			foreach (Thing item in Find.ThingGrid.ThingsAt(sq))
			{
				if (item.def.eType == EntityType.DropPod || item.def.eType == EntityType.ItemSkyFalling)
				{
					return false;
				}
				if (item.def.category != EntityCategory.Plant && GenSpawn.SpawningWipes(ThingDefOf.DropPod, item.def))
				{
					return false;
				}
			}
			return true;
		};
		int num = 5;
		do
		{
			if (GenCellFinder.TryFindRandomMapCellNearWith(center, num, validator, out dropSpot))
			{
				return true;
			}
			num += 3;
		}
		while (num <= 16);
		dropSpot = center;
		return false;
	}

	public static IntVec3 SpotToEatStandingNear(IntVec3 center)
	{
		Predicate<IntVec3> validator = (IntVec3 sq) => (sq.Standable() && !Find.PawnDestinationManager.DestinationIsReserved(sq) && RoomQuery.RoomAt(center) == RoomQuery.RoomAt(sq) && !Find.ThingGrid.CellContains(sq, EntityType.Door) && GenPlace.HaulPlaceBlockerIn(null, sq, checkBlueprints: false) == null) ? true : false;
		if (!GenCellFinder.TryFindRandomMapCellNearWith(center, 8, validator, out var foundSq))
		{
			return center;
		}
		return foundSq;
	}

	internal static IntVec3 FindSiegePositionFrom(IntVec3 entrySpot)
	{
		for (int num = 70; num >= 20; num -= 10)
		{
			if (TryFindSiegePosition(entrySpot, num, out var result))
			{
				return result;
			}
		}
		Log.Error(string.Concat("Could not find siege spot from ", entrySpot, ", using ", entrySpot));
		return entrySpot;
	}

	private static bool TryFindSiegePosition(IntVec3 entrySpot, float minDistToColony, out IntVec3 result)
	{
		IntRect intRect = IntRect.CenteredOn(entrySpot, 60);
		intRect.ClipInsideMap();
		intRect.Expand(-14);
		List<IntVec3> list = new List<IntVec3>();
		foreach (Pawn freeColonist in Find.ListerPawns.FreeColonists)
		{
			list.Add(freeColonist.Position);
		}
		foreach (Building allBuildingsColonistCombatTarget in Find.ListerBuildings.allBuildingsColonistCombatTargets)
		{
			list.Add(allBuildingsColonistCombatTarget.Position);
		}
		float num = minDistToColony * minDistToColony;
		int num2 = 0;
		while (true)
		{
			num2++;
			if (num2 > 200)
			{
				break;
			}
			IntVec3 randomCell = intRect.RandomCell;
			if (!randomCell.Standable() || !randomCell.SupportsStructureType(TerrainAffordance.Heavy) || !randomCell.SupportsStructureType(TerrainAffordance.Light) || !randomCell.CanReach(entrySpot, PathMode.OnSquare, RegionTraverseParameters.For(TraverseMode.NoPassDoors)) || !randomCell.CanReachColony())
			{
				continue;
			}
			bool flag = false;
			for (int i = 0; i < list.Count; i++)
			{
				if ((list[i] - randomCell).LengthHorizontalSquared < num)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			result = randomCell;
			return true;
		}
		result = IntVec3.Invalid;
		return false;
	}
}
