using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.AI;

namespace RimWorld;

public static class ThoughtPredicates
{
	public static bool Hungry(Pawn p)
	{
		return p.food.Food.CurHungerLevel == HungerLevel.Hungry;
	}

	public static bool UrgentlyHungry(Pawn p)
	{
		return p.food.Food.CurHungerLevel == HungerLevel.UrgentlyHungry;
	}

	public static bool Starving(Pawn p)
	{
		return p.food.Food.CurHungerLevel == HungerLevel.Starving;
	}

	public static bool Tired(Pawn p)
	{
		return p.rest != null && p.rest.Rest.CurFatigueLevel == FatigueLevel.Tired;
	}

	public static bool VeryTired(Pawn p)
	{
		return p.rest != null && p.rest.Rest.CurFatigueLevel == FatigueLevel.VeryTired;
	}

	public static bool Exhausted(Pawn p)
	{
		return p.rest != null && p.rest.Rest.CurFatigueLevel == FatigueLevel.Exhausted;
	}

	public static bool EnvironmentUgly(Pawn p)
	{
		return p.psychology.environment.CurBeauty == EnvironmentBeauty.Ugly;
	}

	public static bool EnvironmentVeryUgly(Pawn p)
	{
		return p.psychology.environment.CurBeauty == EnvironmentBeauty.VeryUgly;
	}

	public static bool EnvironmentHideous(Pawn p)
	{
		return p.psychology.environment.CurBeauty == EnvironmentBeauty.Hideous;
	}

	public static bool EnvironmentPretty(Pawn p)
	{
		return p.psychology.environment.CurBeauty == EnvironmentBeauty.Pretty;
	}

	public static bool EnvironmentVeryPretty(Pawn p)
	{
		return p.psychology.environment.CurBeauty == EnvironmentBeauty.VeryPretty;
	}

	public static bool EnvironmentBeautiful(Pawn p)
	{
		return p.psychology.environment.CurBeauty == EnvironmentBeauty.Beautiful;
	}

	public static bool EnvironmentCramped(Pawn p)
	{
		return p.psychology.openness.CurOpenness == EnvironmentOpenness.Cramped;
	}

	public static bool EnvironmentVeryCramped(Pawn p)
	{
		return p.psychology.openness.CurOpenness == EnvironmentOpenness.VeryCramped;
	}

	public static bool EnvironmentSpaciousInterior(Pawn p)
	{
		if (p.psychology.openness.CurOpenness == EnvironmentOpenness.Spacious)
		{
			Room room = p.GetRoom();
			return room != null && !room.TouchesMapEdge;
		}
		return false;
	}

	public static bool EnvironmentDark(Pawn p)
	{
		return !p.Sleeping() && p.psychology.recentMemory.TicksSinceLastLight > 4000;
	}

	public static bool CabinFeverMild(Pawn p)
	{
		if (p.Incapacitated)
		{
			return false;
		}
		if (CabinFeverSerious(p))
		{
			return false;
		}
		return p.psychology.recentMemory.TicksSinceOutdoors > 140000;
	}

	public static bool CabinFeverSerious(Pawn p)
	{
		if (p.Incapacitated)
		{
			return false;
		}
		return p.psychology.recentMemory.TicksSinceOutdoors > 280000;
	}

	public static bool CurrentlyBrokenPsychotic(Pawn p)
	{
		return p.MindState.Sanity == SanityState.Psychotic;
	}

	public static bool CurrentlyBrokenSad(Pawn p)
	{
		return p.MindState.Sanity == SanityState.DazedWander || p.MindState.Sanity == SanityState.GiveUpExit;
	}

	public static bool CurrentlyBrokenPanicFlee(Pawn p)
	{
		return p.MindState.Sanity == SanityState.PanicFlee;
	}

	public static bool PsychologicallyNude(Pawn p)
	{
		return p.apparel.PsychologicallyNude;
	}

	public static bool Imprisoned(Pawn p)
	{
		return p.JailerFaction != null;
	}

	public static bool SharedBedroom(Pawn p)
	{
		return p.ownership.ownedBed != null && p.ownership.OwnedPrivateRoom == null;
	}

	public static bool ColonistLeftUnburied(Pawn p)
	{
		if (p.Faction != Faction.OfColony)
		{
			return false;
		}
		List<Thing> list = Find.ListerThings.ThingsListMatching(ThingRequest.ForGroup(ThingRequestGroup.Corpse));
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				Corpse corpse = (Corpse)list[i];
				if (corpse.Age > 80000 && corpse.sourcePawn.Faction == Faction.OfColony && !corpse.IsInValidStorage())
				{
					return true;
				}
			}
		}
		return false;
	}

	private static Building_PsychicEmanator ExtantShipPart()
	{
		return (Building_PsychicEmanator)Find.ListerThings.ThingsOfDef(ThingDefOf.CrashedShipPart).FirstOrDefault();
	}

	private static PsychicDroneLevel PsychicDroneLevelFor(Pawn p)
	{
		PsychicDroneLevel psychicDroneLevel = PsychicDroneLevel.None;
		Building_PsychicEmanator building_PsychicEmanator = ExtantShipPart();
		if (building_PsychicEmanator != null)
		{
			psychicDroneLevel = building_PsychicEmanator.droneLevel;
		}
		MapCondition_PsychicDrone mapCondition_PsychicDrone = (MapCondition_PsychicDrone)Find.MapConditionManager.ActiveConditionOfDef(MapConditionDefOf.PsychicDrone);
		if (mapCondition_PsychicDrone != null && mapCondition_PsychicDrone.gender == p.gender && MapCondition_PsychicDrone.DroneLevel > psychicDroneLevel)
		{
			psychicDroneLevel = MapCondition_PsychicDrone.DroneLevel;
		}
		return psychicDroneLevel;
	}

	public static bool PsychicDroneLow(Pawn p)
	{
		return PsychicDroneLevelFor(p) == PsychicDroneLevel.Low;
	}

	public static bool PsychicDroneMedium(Pawn p)
	{
		return PsychicDroneLevelFor(p) == PsychicDroneLevel.Medium;
	}

	public static bool PsychicDroneHigh(Pawn p)
	{
		return PsychicDroneLevelFor(p) == PsychicDroneLevel.High;
	}

	public static bool PsychicDroneExtreme(Pawn p)
	{
		return PsychicDroneLevelFor(p) == PsychicDroneLevel.Extreme;
	}
}
