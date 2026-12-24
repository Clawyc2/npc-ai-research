using Verse;

namespace RimWorld;

public static class SocialProperness
{
	public static bool IsSociallyProper(this Thing t, Pawn p)
	{
		return t.IsSociallyProper(p, p.IsPrisonerOfColony);
	}

	public static bool IsSociallyProper(this Thing t, Pawn p, bool forPrisoner)
	{
		if (!p.RaceProps.humanoid)
		{
			return true;
		}
		if (forPrisoner)
		{
			if (p.GetRoom() != t.GetRoom())
			{
				return false;
			}
		}
		else
		{
			if (t.def == ThingDefOf.NutrientPasteDispenser)
			{
				return true;
			}
			if (t.Position.IsInPrisonCell())
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsSociallyProper(this IntVec3 Dest, Pawn p)
	{
		if (p.IsPrisonerOfColony && !Dest.IsInPrisonCell())
		{
			return false;
		}
		if (p.Faction == Faction.OfColony && Dest.IsInPrisonCell())
		{
			return false;
		}
		return true;
	}
}
