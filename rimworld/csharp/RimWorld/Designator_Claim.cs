using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Designator_Claim : Designator
{
	public Designator_Claim()
	{
		defaultLabel = "DesignatorClaim".Translate();
		defaultDesc = "DesignatorClaimDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/Claim");
		dragSound = SoundDefOf.Drag_Standard;
		useMouseIcon = true;
		designateSucceededSound = SoundDef.Named("DesignateClaimSucceeded");
		hotKey = KeyBinds.designatorClaim;
	}

	public override AcceptanceReport CanDesignateAt(IntVec3 sq)
	{
		if (!sq.InBounds())
		{
			return false;
		}
		if (sq.Fogged())
		{
			return false;
		}
		return ClaimablesInCell(sq).Any();
	}

	public override void DesignateAtSingle(IntVec3 loc)
	{
		foreach (Thing item in ClaimablesInCell(loc))
		{
			item.SetFactionDirect(Faction.OfColony);
		}
	}

	private IEnumerable<Thing> ClaimablesInCell(IntVec3 sq)
	{
		foreach (Thing t in sq)
		{
			if (t is Building b && !b.def.building.naturalBuilding && b.Faction == null && Find.DesignationManager.DesignationOn(t, DesignationDefOf.Claim) == null)
			{
				yield return t;
			}
		}
	}
}
