using UnityEngine;
using Verse;

namespace RimWorld;

public class Designator_Mine : Designator
{
	public Designator_Mine()
	{
		defaultLabel = "DesignatorMine".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/Mine");
		defaultDesc = "DesignatorMineDesc".Translate();
		useMouseIcon = true;
		dragSound = SoundDefOf.Drag_Standard;
		designateSucceededSound = SoundDef.Named("DesignateMineSucceeded");
		hotKey = KeyBinds.designatorMine;
		tutorHighlightTag = "DesignatorMine";
	}

	public override AcceptanceReport CanDesignateAt(IntVec3 sq)
	{
		if (!sq.InBounds())
		{
			return false;
		}
		if (Find.DesignationManager.DesignationAt(sq, DesignationDefOf.Mine) != null)
		{
			return AcceptanceReport.WasRejected;
		}
		if (sq.Fogged())
		{
			return true;
		}
		if (MineUtility.MineableInCell(sq) == null)
		{
			return AcceptanceReport.WasRejected;
		}
		return AcceptanceReport.WasAccepted;
	}

	public override void DesignateAtSingle(IntVec3 loc)
	{
		Find.DesignationManager.AddDesignation(new Designation(loc, DesignationDefOf.Mine));
	}

	public override void FinalizeDesignationSucceeded()
	{
		base.FinalizeDesignationSucceeded();
		KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.Mining, KnowledgeAmount.SpecificInteraction);
	}

	public override void FinalizeDesignationFailed()
	{
	}

	public override void DesignatorUpdate()
	{
		GenUI.RenderMouseoverBracket();
	}
}
