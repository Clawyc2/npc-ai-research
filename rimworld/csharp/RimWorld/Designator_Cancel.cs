using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Designator_Cancel : Designator
{
	public Designator_Cancel()
	{
		defaultLabel = "DesignatorCancel".Translate();
		defaultDesc = "DesignatorCancelDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/Cancel");
		useMouseIcon = true;
		designateSucceededSound = SoundDef.Named("DesignateCancelSucceeded");
		designateSucceededSound = SoundDef.Named("DesignateCancelFailed");
		hotKey = KeyBinds.designatorCancel;
	}

	public override AcceptanceReport CanDesignateAt(IntVec3 sq)
	{
		if (!sq.InBounds())
		{
			return false;
		}
		if (Find.DesignationManager.AllDesignationsAt(sq).Count() > 0)
		{
			return AcceptanceReport.WasAccepted;
		}
		Thing thing = Find.ThingGrid.ThingAt(sq, EntityType.Blueprint);
		if (thing != null && thing.Faction == Faction.OfColony)
		{
			return AcceptanceReport.WasAccepted;
		}
		Thing thing2 = Find.ThingGrid.ThingAt(sq, EntityType.Frame);
		if (thing2 != null && thing2.Faction == Faction.OfColony)
		{
			return AcceptanceReport.WasAccepted;
		}
		return AcceptanceReport.WasRejected;
	}

	public override void DesignateAtSingle(IntVec3 loc)
	{
		foreach (Designation item in Find.DesignationManager.AllDesignationsAt(loc).ToList())
		{
			Find.DesignationManager.RemoveDesignation(item);
		}
		Blueprint blueprint = (Blueprint)Find.ThingGrid.ThingAt(loc, EntityType.Blueprint);
		if (blueprint != null && blueprint.Faction == Faction.OfColony)
		{
			blueprint.CancelBlueprint();
		}
		Frame frame = (Frame)Find.ThingGrid.ThingAt(loc, EntityType.Frame);
		if (frame != null && frame.Faction == Faction.OfColony)
		{
			frame.Cancel();
		}
	}

	public override void DesignatorUpdate()
	{
		GenUI.RenderMouseoverBracket();
	}
}
