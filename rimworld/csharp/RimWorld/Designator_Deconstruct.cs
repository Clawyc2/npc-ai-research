using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Designator_Deconstruct : Designator
{
	public Designator_Deconstruct()
	{
		defaultLabel = "DesignatorDeconstruct".Translate();
		defaultDesc = "DesignatorDeconstructDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/Deconstruct");
		dragSound = SoundDefOf.Drag_Standard;
		useMouseIcon = true;
		designateSucceededSound = SoundDef.Named("DesignateDeconstructSucceeded");
		hotKey = KeyBinds.designatorDeconstruct;
	}

	public override AcceptanceReport CanDesignateAt(IntVec3 loc)
	{
		if (!loc.InBounds())
		{
			return false;
		}
		Thing thing = TopDeconstructibleInCell(loc);
		if (thing != null)
		{
			return AcceptanceReport.WasAccepted;
		}
		return AcceptanceReport.WasRejected;
	}

	public override void DesignateAtSingle(IntVec3 loc)
	{
		Thing thing = TopDeconstructibleInCell(loc);
		if (Game.godModeOn || thing.def.workToBuild == 0f || thing.def.eType == EntityType.Frame)
		{
			thing.Destroy(DestroyMode.Cancel);
			return;
		}
		Designation newDes = new Designation(thing, DesignationDefOf.Deconstruct);
		Find.DesignationManager.AddDesignation(newDes);
	}

	private static Thing TopDeconstructibleInCell(IntVec3 loc)
	{
		foreach (Thing item in from t in Find.ThingGrid.ThingsAt(loc)
			orderby t.def.altitudeLayer descending
			select t)
		{
			if ((!Game.godModeOn && item.Faction != Faction.OfColony) || Find.DesignationManager.DesignationOn(item, DesignationDefOf.Deconstruct) != null || item.def.category != EntityCategory.Building)
			{
				continue;
			}
			return item;
		}
		return null;
	}

	public override void DesignatorUpdate()
	{
		GenUI.RenderMouseoverBracket();
	}
}
