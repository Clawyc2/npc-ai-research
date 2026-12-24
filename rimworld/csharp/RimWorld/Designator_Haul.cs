using UnityEngine;
using Verse;

namespace RimWorld;

public class Designator_Haul : Designator
{
	public Designator_Haul()
	{
		defaultLabel = "DesignatorHaulThings".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/Haul");
		defaultDesc = "DesignatorHaulThingsDesc".Translate();
		dragSound = SoundDefOf.Drag_Standard;
		useMouseIcon = true;
		designateSucceededSound = SoundDef.Named("DesignateHaulSucceeded");
		designateFailedSound = SoundDef.Named("DesignateHaulFailed");
		hotKey = KeyBinds.designatorHaul;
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
		Thing firstHaulable = sq.GetFirstHaulable();
		if (firstHaulable == null || firstHaulable.IsInValidStorage())
		{
			return "NothingToHaulHere".Translate();
		}
		if (Find.DesignationManager.DesignationOn(firstHaulable, DesignationDefOf.Haul) != null)
		{
			return false;
		}
		return AcceptanceReport.WasAccepted;
	}

	public override void DesignateAtSingle(IntVec3 sq)
	{
		Find.DesignationManager.AddDesignation(new Designation(sq.GetFirstHaulable(), DesignationDefOf.Haul));
	}

	public override void FinalizeDesignationFailed()
	{
		base.FinalizeDesignationFailed();
		Messages.Message("MessageMustDesignateHaulable".Translate(), MessageSound.Reject);
	}

	public override void DesignatorUpdate()
	{
		GenUI.RenderMouseoverBracket();
	}
}
