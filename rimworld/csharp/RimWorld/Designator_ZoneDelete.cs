using UnityEngine;
using Verse;

namespace RimWorld;

public class Designator_ZoneDelete : Designator_Zone
{
	public Designator_ZoneDelete()
	{
		defaultLabel = "DesignatorZoneDelete".Translate();
		defaultDesc = "DesignatorZoneDeleteDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/ZoneDelete");
		dragSound = SoundDefOf.Drag_Standard;
		useMouseIcon = true;
		designateSucceededSound = SoundDef.Named("DesignateDeleteZoneSucceeded");
		designateFailedSound = SoundDef.Named("DesignateDeleteZoneFailed");
		hotKey = KeyBinds.designatorZoneDelete;
	}

	public override AcceptanceReport CanDesignateAt(IntVec3 sq)
	{
		if (!sq.InBounds())
		{
			return false;
		}
		if (sq.Fogged() || !sq.InBounds())
		{
			return false;
		}
		if (Find.ZoneManager.ZoneAt(sq) == null)
		{
			return false;
		}
		return true;
	}

	public override void DesignateAtSingle(IntVec3 sq)
	{
		Find.ZoneManager.ZoneAt(sq).RemoveCell(sq);
	}
}
