using System;
using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class TargetingParameters
{
	public bool canTargetLocations;

	public bool canTargetSelf;

	public bool canTargetPawns;

	public bool canTargetFires;

	public bool canTargetBuildings;

	public bool canTargetItems;

	public List<Faction> onlyTargetFactions;

	public Predicate<TargetPack> validator;

	public bool onlyTargetFlammables;

	public Thing targetSpecificThing;

	public bool mustBeSelectable;

	public bool neverTargetDoors;

	public bool neverTargetIncapacitated;

	public bool onlyTargetBarriers;

	public bool onlyTargetDamagedThings;

	public bool worldObjectTargetsMustBeAutoAttackable;

	public bool onlyTargetIncapacitatedPawns;

	public bool CanTarget(TargetPack targ)
	{
		if (validator != null && !validator(targ))
		{
			return false;
		}
		if (targ.Thing == null)
		{
			return canTargetLocations;
		}
		if (neverTargetDoors && targ.Thing.def.eType == EntityType.Door)
		{
			return false;
		}
		if (onlyTargetDamagedThings && targ.Thing.health == targ.Thing.def.maxHealth)
		{
			return false;
		}
		if (onlyTargetFlammables && !targ.Thing.def.Flammable)
		{
			return false;
		}
		if (mustBeSelectable && !targ.Thing.SelectableNow())
		{
			return false;
		}
		if (targetSpecificThing != null && targ.Thing == targetSpecificThing)
		{
			return true;
		}
		if (canTargetFires && targ.Thing.def.eType == EntityType.Fire)
		{
			return true;
		}
		if (canTargetPawns && targ.Thing.def.eType == EntityType.Pawn)
		{
			if (((Pawn)targ.Thing).Incapacitated)
			{
				if (neverTargetIncapacitated)
				{
					return false;
				}
			}
			else if (onlyTargetIncapacitatedPawns)
			{
				return false;
			}
			if (onlyTargetFactions != null && !onlyTargetFactions.Contains(targ.Thing.Faction))
			{
				return false;
			}
			return true;
		}
		if (canTargetBuildings && targ.Thing.def.category == EntityCategory.Building)
		{
			if (onlyTargetBarriers && !targ.Thing.def.regionBarrier)
			{
				return false;
			}
			if (onlyTargetFactions != null && !onlyTargetFactions.Contains(targ.Thing.Faction))
			{
				return false;
			}
			return true;
		}
		if (canTargetItems)
		{
			if (worldObjectTargetsMustBeAutoAttackable && !targ.Thing.def.isAutoAttackableWorldObject)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public static TargetingParameters ForSelf(Pawn p)
	{
		TargetingParameters targetingParameters = new TargetingParameters();
		targetingParameters.targetSpecificThing = p;
		return targetingParameters;
	}

	public static TargetingParameters ForArrest(Pawn p)
	{
		TargetingParameters targetingParameters = new TargetingParameters();
		targetingParameters.canTargetPawns = true;
		targetingParameters.validator = delegate(TargetPack targ)
		{
			if (!targ.HasThing || !(targ.Thing is Pawn) || !((Pawn)targ.Thing).CanBeArrested())
			{
				return false;
			}
			return (!((Pawn)targ.Thing).IsPrisonerOfColony || !targ.Thing.Position.IsInPrisonCell()) ? true : false;
		};
		return targetingParameters;
	}

	public static TargetingParameters ForAttack(Pawn p)
	{
		TargetingParameters targetingParameters = new TargetingParameters();
		targetingParameters.canTargetPawns = true;
		targetingParameters.canTargetBuildings = true;
		targetingParameters.canTargetItems = true;
		targetingParameters.worldObjectTargetsMustBeAutoAttackable = true;
		targetingParameters.validator = (TargetPack targ) => targ.HasThing && (targ.Thing.HostileTo(Faction.OfColony) || (targ.Thing is Pawn && !((Pawn)targ.Thing).RaceProps.humanoid));
		return targetingParameters;
	}

	public static TargetingParameters ForRescue(Pawn p)
	{
		TargetingParameters targetingParameters = new TargetingParameters();
		targetingParameters.canTargetPawns = true;
		targetingParameters.onlyTargetIncapacitatedPawns = true;
		return targetingParameters;
	}

	public static TargetingParameters ForStrip(Pawn p)
	{
		TargetingParameters targetingParameters = new TargetingParameters();
		targetingParameters.canTargetPawns = true;
		targetingParameters.onlyTargetIncapacitatedPawns = true;
		targetingParameters.canTargetItems = true;
		targetingParameters.validator = (TargetPack targ) => targ.HasThing && targ.Thing is Strippable && ((Strippable)targ.Thing).AnythingToStrip();
		return targetingParameters;
	}
}
