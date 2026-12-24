using Verse;

namespace RimWorld;

public class SpecialThingFilterWorker_Rotten : SpecialThingFilterWorker
{
	public override bool Matches(Thing t)
	{
		if (!(t is ThingWithComponents thingWithComponents))
		{
			return false;
		}
		CompRottable comp = thingWithComponents.GetComp<CompRottable>();
		if (comp == null)
		{
			return false;
		}
		return comp.Stage != RotStage.Fresh;
	}
}
