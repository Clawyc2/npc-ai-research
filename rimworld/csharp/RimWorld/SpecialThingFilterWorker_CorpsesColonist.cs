using Verse;

namespace RimWorld;

public class SpecialThingFilterWorker_CorpsesColonist : SpecialThingFilterWorker
{
	public override bool Matches(Thing t)
	{
		if (!(t is Corpse corpse))
		{
			return false;
		}
		if (!corpse.sourcePawn.def.race.humanoid)
		{
			return false;
		}
		return corpse.sourcePawn.Faction == Faction.OfColony;
	}
}
