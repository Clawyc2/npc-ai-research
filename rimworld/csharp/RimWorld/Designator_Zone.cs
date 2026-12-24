using Verse;

namespace RimWorld;

public abstract class Designator_Zone : Designator
{
	public override void DesignatorUpdate()
	{
		base.DesignatorUpdate();
		GenUI.RenderMouseoverBracket();
		OverlayDrawHandler.DrawZonesThisFrame();
		if (Find.Selector.SelectedZone != null)
		{
			GenDraw.DrawFieldEdges(Find.Selector.SelectedZone.Cells);
		}
	}
}
