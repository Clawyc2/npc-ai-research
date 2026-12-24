using Verse;

namespace RimWorld;

public class WorkGiver_HaulCorpses : WorkGiver_Haul
{
	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForGroup(ThingRequestGroup.Corpse);

	public WorkGiver_HaulCorpses(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}
}
