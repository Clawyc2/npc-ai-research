using RimWorld;

namespace Verse;

public class SubEffecter_InteractSymbol : SubEffecter
{
	private Mote interactMote;

	public SubEffecter_InteractSymbol(SubEffecterDef def)
		: base(def)
	{
	}

	public override void SubEffectTick(Thing A, Thing B)
	{
		if (interactMote == null)
		{
			interactMote = MoteMaker.MakeInteractionOverlay(def.texName, A, B);
		}
	}

	public override void SubCleanup()
	{
		if (interactMote != null)
		{
			interactMote.Destroy();
		}
	}
}
