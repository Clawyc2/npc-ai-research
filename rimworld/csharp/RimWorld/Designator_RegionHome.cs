using Verse;

namespace RimWorld;

public abstract class Designator_RegionHome : Designator
{
	private DesignateMode mode;

	public Designator_RegionHome(DesignateMode mode)
	{
		this.mode = mode;
		dragSound = SoundDefOf.Drag_Standard;
		useMouseIcon = true;
		designateSucceededSound = SoundDef.Named("DesignateHomeRegionSucceeded");
		designateFailedSound = SoundDef.Named("DesignateHomeRegionFailed");
		hotKey = KeyBinds.designatorRegionHomeOn;
		tutorHighlightTag = "DesignatorHomeRegion";
	}

	public override AcceptanceReport CanDesignateAt(IntVec3 sq)
	{
		if (!sq.InBounds())
		{
			return false;
		}
		bool flag = Find.HomeRegionGrid.Get(sq);
		if (mode == DesignateMode.Add)
		{
			return !flag;
		}
		return flag;
	}

	public override void DesignateAtSingle(IntVec3 sq)
	{
		Find.HomeRegionGrid.Set(sq, mode == DesignateMode.Add);
	}

	public override void FinalizeDesignationSucceeded()
	{
		base.FinalizeDesignationSucceeded();
		KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.HomeRegion, KnowledgeAmount.SpecificInteraction);
	}

	public override void DesignatorUpdate()
	{
		GenUI.RenderMouseoverBracket();
		OverlayDrawHandler.DrawHomeRegionOverlayThisFrame();
	}
}
