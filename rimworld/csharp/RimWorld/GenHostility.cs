using Verse;
using Verse.AI;

namespace RimWorld;

public static class GenHostility
{
	public static bool HostileTo(this Thing me, Thing other)
	{
		if (other.Destroyed || me.Destroyed)
		{
			return false;
		}
		Pawn pawn = other as Pawn;
		Pawn pawn2 = me as Pawn;
		if (pawn != null)
		{
			if (pawn.MindState.Sanity == SanityState.Psychotic)
			{
				return true;
			}
			if (pawn2.Faction != null && pawn.JailerFaction == pawn2.Faction)
			{
				return false;
			}
		}
		if (pawn2 != null)
		{
			if (pawn2.MindState.Sanity == SanityState.Psychotic)
			{
				return true;
			}
			if (pawn2.Faction != null && pawn2.JailerFaction == other.Faction)
			{
				return false;
			}
		}
		if (me.Faction == null || other.Faction == null)
		{
			return false;
		}
		if (pawn2 != null && pawn != null && pawn2.JailerFaction != null && pawn.JailerFaction != null)
		{
			return false;
		}
		return me.Faction.IsHostileToward(other.Faction);
	}

	public static bool HostileTo(this Thing me, Faction otherFaction)
	{
		if (me is Pawn pawn)
		{
			if (pawn.MindState.Sanity == SanityState.Psychotic)
			{
				return true;
			}
			if (pawn.JailerFaction == otherFaction)
			{
				return false;
			}
		}
		if (otherFaction == null || me.Faction == null)
		{
			return false;
		}
		return me.Faction.IsHostileToward(otherFaction);
	}

	public static bool CanBeArrested(this Pawn pawn)
	{
		if (!pawn.RaceProps.humanoid)
		{
			return false;
		}
		if (pawn.MindState.Sanity == SanityState.Psychotic)
		{
			return false;
		}
		return !pawn.HostileTo(Faction.OfColony);
	}
}
