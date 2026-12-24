using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.SquadAI;

namespace Verse.AI;

public static class GenAI
{
	public static Thing BestShootTargetFromCurrentPosition(IntVec3 root, Thing searcher, Predicate<Thing> validator, float maxDistance, float minDistance, bool needsLOS, bool allowBurningTargets = true)
	{
		return BestShootTarget(root, searcher, validator, maxDistance, minDistance, needsLOS, needsLOS, requireReachable: false, allowBurningTargets);
	}

	public static Thing BestShootTarget(IntVec3 root, Thing searcher, Predicate<Thing> validator, float maxDistance, float minDistance, bool needsLOStoPawns, bool needsLOStoNonPawns, bool requireReachable, bool allowBurningTargets = true)
	{
		Pawn searcherPawn = searcher as Pawn;
		Brain brain = null;
		if (searcherPawn != null)
		{
			brain = searcherPawn.GetSquadBrain();
		}
		IEnumerable<Thing> enumerable;
		if (brain != null)
		{
			enumerable = brain.GetAttackTargets();
		}
		else
		{
			enumerable = PawnTargetsFor(searcher.Faction);
			if (searcher is Building_TurretGun && searcher.Faction.IsHostileToward(Faction.OfColony))
			{
				enumerable = enumerable.Concat(Find.ListerBuildings.allBuildingsColonistCombatTargets.Cast<Thing>());
			}
		}
		bool EMP = false;
		if (searcher is Pawn pawn && pawn.equipment != null && pawn.equipment.primary != null && pawn.equipment.primary.AllVerbs.Any())
		{
			IEnumerable<Verb> source = pawn.equipment.primary.AllVerbs.Where((Verb x) => x.verbProps != null && x.verbProps.projectileDef.projectile.damageDef == DamageTypeDefOf.EMP);
			if (source.Any())
			{
				EMP = true;
			}
		}
		if (searcher is Building_TurretGun building_TurretGun && building_TurretGun.gun != null && building_TurretGun.gun.verb.verbProps.projectileDef.projectile.damageDef == DamageTypeDefOf.EMP)
		{
			EMP = true;
		}
		float minDistanceSquared = minDistance * minDistance;
		Predicate<Thing> validator2 = delegate(Thing t)
		{
			if (validator != null && !validator(t))
			{
				return false;
			}
			if ((root - t.Position).LengthHorizontalSquared < minDistanceSquared)
			{
				return false;
			}
			if ((needsLOStoPawns || needsLOStoNonPawns) && !searcher.CanSee(t))
			{
				if (t is Pawn)
				{
					if (needsLOStoPawns)
					{
						return false;
					}
				}
				else if (needsLOStoNonPawns)
				{
					return false;
				}
			}
			Pawn pawn2 = t as Pawn;
			if (pawn2 != null && pawn2.Incapacitated)
			{
				return false;
			}
			if (EMP && pawn2 != null && pawn2.def.race.isFlesh)
			{
				return false;
			}
			if (!allowBurningTargets && t.IsBurning())
			{
				return false;
			}
			return (!requireReachable || Reachability.CanReach(traverseParams: (searcherPawn == null) ? ((RegionTraverseParameters)TraverseMode.NoPassDoors) : RegionTraverseParameters.For(searcherPawn), start: root, dest: t, pathMode: PathMode.Touch)) ? true : false;
		};
		return GenClosest.ClosestThingGlobal(searcher.Position, enumerable, maxDistance, validator2);
	}

	public static IEnumerable<Thing> PawnTargetsFor(Faction faction)
	{
		return (from pawn in Find.ListerPawns.PawnsHostileTo(faction)
			where !pawn.Incapacitated
			select pawn).Select((Func<Pawn, Thing>)((Pawn pawn) => pawn));
	}

	public static bool CanSee(this Thing seer, Thing target)
	{
		foreach (IntVec3 item in ShootLeanUtility.ShootingSourcesFromTo(seer.Position, target.Position))
		{
			foreach (IntVec3 item2 in ShootLeanUtility.ShootableSquaresOf(target))
			{
				if (GenSight.LineOfSight(item, item2, skipFirstSquare: true))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool MachinesLike(Faction machineFaction, Pawn p)
	{
		if (p.Faction == null)
		{
			return false;
		}
		if (p.JailerFaction == machineFaction)
		{
			return false;
		}
		return !p.Faction.IsHostileToward(machineFaction);
	}

	public static bool CanUseItem(Pawn p, Thing item)
	{
		if (item.IsForbidden(p.Faction))
		{
			return false;
		}
		if (!p.CanReserveAndReach(item, ReservationType.Total, PathMode.ClosestTouch))
		{
			return false;
		}
		return true;
	}
}
