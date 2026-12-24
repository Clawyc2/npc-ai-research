using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using Verse.AI;

namespace RimWorld.SquadAI;

public static class SiegeBlueprintPlacer
{
	private const int MaxArtyCount = 2;

	public const float ArtyCost = 60f;

	private const int MinSandbagDistSquared = 36;

	private static IntVec3 center;

	private static Faction faction;

	private static List<IntVec3> placedSandbagLocs = new List<IntVec3>();

	private static readonly IntRange NumSandbagRange = new IntRange(2, 4);

	private static readonly IntRange SandbagLengthRange = new IntRange(2, 7);

	public static IEnumerable<Blueprint> PlaceBlueprints(IntVec3 placeCenter, Faction placeFaction, float points)
	{
		center = placeCenter;
		faction = placeFaction;
		foreach (Blueprint item in PlaceSandbagBlueprints())
		{
			yield return item;
		}
		foreach (Blueprint item2 in PlaceArtilleryBlueprints(points))
		{
			yield return item2;
		}
	}

	private static bool CanPlaceBlueprintAt(IntVec3 root, IntRot rot, ThingDef buildingDef)
	{
		return BlueprintPlaceUtility.CanPlaceBlueprintAt(buildingDef, root, rot).accepted;
	}

	private static IEnumerable<Blueprint> PlaceSandbagBlueprints()
	{
		placedSandbagLocs.Clear();
		int numSandbags = NumSandbagRange.RandomInRange;
		for (int i = 0; i < numSandbags; i++)
		{
			IntVec3 bagRoot = FindSandbagRoot();
			if (!bagRoot.IsValid)
			{
				break;
			}
			IntRot growDirA = ((bagRoot.x <= center.x) ? IntRot.east : IntRot.west);
			IntRot growDirB = ((bagRoot.z <= center.z) ? IntRot.north : IntRot.south);
			foreach (Blueprint item in MakeSandbagLine(bagRoot, growDirA, SandbagLengthRange.RandomInRange))
			{
				yield return item;
			}
			bagRoot += growDirB.FacingSquare;
			foreach (Blueprint item2 in MakeSandbagLine(bagRoot, growDirB, SandbagLengthRange.RandomInRange))
			{
				yield return item2;
			}
		}
	}

	private static IEnumerable<Blueprint> MakeSandbagLine(IntVec3 root, IntRot growDir, int maxLength)
	{
		IntVec3 cur = root;
		for (int i = 0; i < maxLength; i++)
		{
			if (!CanPlaceBlueprintAt(cur, IntRot.north, ThingDefOf.Sandbags))
			{
				break;
			}
			yield return ConstructionUtility.PlaceBlueprintOf(ThingDefOf.Sandbags, cur, IntRot.north, faction);
			placedSandbagLocs.Add(cur);
			cur += growDir.FacingSquare;
		}
	}

	private static IEnumerable<Blueprint> PlaceArtilleryBlueprints(float points)
	{
		IEnumerable<ThingDef> artyDefs = DefDatabase<ThingDef>.AllDefs.Where((ThingDef def) => def.building != null && def.building.buildingTags.Contains("Artillery_BaseDestroyer"));
		int numArtillery2 = Mathf.RoundToInt(points / 60f);
		numArtillery2 = Mathf.Clamp(numArtillery2, 1, 2);
		for (int i = 0; i < numArtillery2; i++)
		{
			IntRot rot = IntRot.random;
			ThingDef artyDef = artyDefs.RandomElement();
			IntVec3 artySpot = FindArtySpot(artyDef, rot);
			if (!artySpot.IsValid)
			{
				break;
			}
			yield return ConstructionUtility.PlaceBlueprintOf(artyDef, artySpot, rot, faction);
			points -= 60f;
		}
	}

	private static IntVec3 FindSandbagRoot()
	{
		IntRect intRect = IntRect.CenteredOn(center, 13);
		intRect.ClipInsideMap();
		IntRect intRect2 = IntRect.CenteredOn(center, 8);
		intRect2.ClipInsideMap();
		int num = 0;
		IntVec3 randomCell;
		while (true)
		{
			num++;
			if (num > 200)
			{
				return IntVec3.Invalid;
			}
			randomCell = intRect.RandomCell;
			if (intRect2.Contains(randomCell) || !randomCell.CanReach(center, PathMode.OnSquare, TraverseMode.NoPassDoors) || !CanPlaceBlueprintAt(randomCell, IntRot.north, ThingDefOf.Sandbags))
			{
				continue;
			}
			bool flag = false;
			for (int i = 0; i < placedSandbagLocs.Count; i++)
			{
				float lengthHorizontalSquared = (placedSandbagLocs[i] - randomCell).LengthHorizontalSquared;
				if (lengthHorizontalSquared < 36f)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				break;
			}
		}
		return randomCell;
	}

	private static IntVec3 FindArtySpot(ThingDef artyDef, IntRot rot)
	{
		IntRect intRect = IntRect.CenteredOn(center, 8);
		intRect.ClipInsideMap();
		int num = 0;
		IntVec3 randomCell;
		do
		{
			num++;
			if (num > 200)
			{
				return IntVec3.Invalid;
			}
			randomCell = intRect.RandomCell;
		}
		while (!randomCell.CanReach(center, PathMode.OnSquare, TraverseMode.NoPassDoors) || !CanPlaceBlueprintAt(randomCell, rot, artyDef));
		return randomCell;
	}
}
