using Verse;

namespace RimWorld;

public abstract class Designator_Plants : Designator
{
	public Designator_Plants()
	{
	}

	public override void DesignatorUpdate()
	{
		GenUI.RenderMouseoverBracket();
	}
}
