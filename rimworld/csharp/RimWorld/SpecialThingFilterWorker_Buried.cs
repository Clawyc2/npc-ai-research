using Verse;

namespace RimWorld;

public class SpecialThingFilterWorker_Buried : SpecialThingFilterWorker
{
	public override bool Matches(Thing t)
	{
		return t.IsBuried();
	}
}
