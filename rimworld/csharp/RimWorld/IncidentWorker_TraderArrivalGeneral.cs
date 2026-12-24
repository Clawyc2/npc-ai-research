using System.Linq;
using Verse;

namespace RimWorld;

public class IncidentWorker_TraderArrivalGeneral : IncidentWorker_TraderArrival
{
	protected override TradeShip TryGenerateNewTrader()
	{
		if (DefDatabase<TraderKindDef>.AllDefs.Where((TraderKindDef d) => !d.tradesSlaves).TryRandomElement(out var foundItem))
		{
			return new TradeShip(foundItem);
		}
		return null;
	}
}
