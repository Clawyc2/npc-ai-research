using Verse;

namespace RimWorld;

public abstract class IncidentWorker_TraderArrival : IncidentWorker
{
	public override bool TryExecute(IncidentParms parms)
	{
		if (Find.VisitorManager.passingShips.Count >= 4)
		{
			return false;
		}
		TradeShip tradeShip = TryGenerateNewTrader();
		if (tradeShip == null)
		{
			Log.Error("Did not find any usable trader for incident " + ToString());
			return false;
		}
		if (Find.ListerBuildings.ColonistsHaveBuilding(ThingDefOf.CommsConsole))
		{
			Find.History.AddGameEvent("TraderArrival".Translate(tradeShip.name, tradeShip.def.label), GameEventType.Good, sendLetter: true, string.Empty);
		}
		Find.VisitorManager.AddVisitor(tradeShip);
		return true;
	}

	protected abstract TradeShip TryGenerateNewTrader();
}
