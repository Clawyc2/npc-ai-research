using System.Linq;
using Verse;
using Verse.AI;

namespace RimWorld;

public class Alert_NeedGrave : Alert
{
	public override AlertReport Report
	{
		get
		{
			Thing thing = (from h in Find.ListerThings.ThingsInGroup(ThingRequestGroup.Corpse)
				where !h.IsForbidden(Faction.OfColony) && !h.IsBuried()
				select h).FirstOrDefault();
			if (thing == null)
			{
				return false;
			}
			if (thing.IsInValidStorage())
			{
				return false;
			}
			if (Find.Reservations.ReserverOf(thing, ReservationType.Total, Faction.OfColony) != null)
			{
				return false;
			}
			if (StoreUtility.TryFindBestStoreCellFor(thing, StoragePriority.Unstored, Faction.OfColony, out var _))
			{
				return false;
			}
			return thing;
		}
	}

	public Alert_NeedGrave()
	{
		priority = AlertPriority.High;
		baseLabel = "NeedGrave".Translate();
		baseExplanation = "NeedGraveDesc".Translate();
	}
}
