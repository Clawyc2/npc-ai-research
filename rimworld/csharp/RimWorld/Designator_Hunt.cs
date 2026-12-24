using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Designator_Hunt : Designator
{
	public Designator_Hunt()
	{
		defaultLabel = "DesignatorHunt".Translate();
		defaultDesc = "DesignatorHuntDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/Hunt");
		dragSound = SoundDefOf.Drag_Standard;
		useMouseIcon = true;
		designateSucceededSound = SoundDef.Named("DesignateHuntSucceeded");
		hotKey = KeyBinds.designatorHunt;
	}

	public override AcceptanceReport CanDesignateAt(IntVec3 sq)
	{
		if (!sq.InBounds())
		{
			return false;
		}
		return HuntablesInCell(sq).Any();
	}

	public override void DesignateAtSingle(IntVec3 loc)
	{
		foreach (Pawn item in HuntablesInCell(loc))
		{
			Find.DesignationManager.AddDesignation(new Designation(item, DesignationDefOf.Hunt));
		}
	}

	private IEnumerable<Pawn> HuntablesInCell(IntVec3 sq)
	{
		foreach (Thing t in sq)
		{
			if (t.def.eType == EntityType.Pawn && !t.def.race.humanoid && Find.DesignationManager.DesignationOn(t, DesignationDefOf.Hunt) == null)
			{
				yield return (Pawn)t;
			}
		}
	}
}
