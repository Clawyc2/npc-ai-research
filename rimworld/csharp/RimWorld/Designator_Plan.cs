using Verse;

namespace RimWorld;

public abstract class Designator_Plan : Designator
{
	private DesignateMode mode;

	private DesignationDef desDef = DefDatabase<DesignationDef>.GetNamed("Plan");

	public Designator_Plan(DesignateMode mode)
	{
		this.mode = mode;
		dragSound = SoundDefOf.Drag_Standard;
		useMouseIcon = true;
		hotKey = KeyBinds.designatorPlan;
		desDef = DefDatabase<DesignationDef>.GetNamed("Plan");
	}

	public override AcceptanceReport CanDesignateAt(IntVec3 sq)
	{
		if (!sq.InBounds())
		{
			return false;
		}
		if (sq.InNoBuildEdgeArea())
		{
			return "TooCloseToMapEdge".Translate();
		}
		if (mode == DesignateMode.Add)
		{
			if (Find.DesignationManager.DesignationAt(sq, desDef) != null)
			{
				return false;
			}
		}
		else if (mode == DesignateMode.Remove && Find.DesignationManager.DesignationAt(sq, desDef) == null)
		{
			return false;
		}
		return true;
	}

	public override void DesignateAtSingle(IntVec3 sq)
	{
		if (mode == DesignateMode.Add)
		{
			Find.DesignationManager.AddDesignation(new Designation(sq, desDef));
		}
		else if (mode == DesignateMode.Remove)
		{
			Find.DesignationManager.DesignationAt(sq, desDef).Delete();
		}
	}

	public override void DesignatorUpdate()
	{
		GenUI.RenderMouseoverBracket();
		GenDraw.DrawNoBuildEdgeRegion();
	}
}
