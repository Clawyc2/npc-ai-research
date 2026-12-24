using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public class IncidentWorker_NeutralGroup : IncidentWorker
{
	protected bool TryResolveParms(IncidentParms parms)
	{
		if (!parms.spawnCenter.IsValid)
		{
			parms.spawnCenter = RCellFinder.RandomPawnEntryCell();
		}
		if (parms.faction == null && !Find.FactionManager.AllFactionsVisible.Where((Faction fac) => fac != Faction.OfColony && !fac.IsHostileToward(Faction.OfColony)).TryRandomElement(out parms.faction))
		{
			parms.faction = null;
		}
		if (parms.faction == null)
		{
			return false;
		}
		if (parms.threatPoints < 0f)
		{
			float value = Rand.Value;
			if (value < 0.3f)
			{
				parms.threatPoints = 1f;
			}
			else if (value < 0.6f)
			{
				parms.threatPoints = Rand.Range(40, 140);
			}
			else if (value < 0.95f)
			{
				parms.threatPoints = Rand.Range(140, 200);
			}
			else
			{
				parms.threatPoints = Rand.Range(200, 500);
			}
		}
		return true;
	}

	protected List<Pawn> SpawnPawns(IncidentParms parms)
	{
		List<Pawn> list = PawnGroupMaker.GenerateArrivingPawns(parms, parms.faction, warnOnZeroResults: false).ToList();
		foreach (Pawn item in list)
		{
			IntVec3 loc = GenCellFinder.RandomStandableClosewalkCellNear(parms.spawnCenter, 5);
			GenSpawn.Spawn(item, loc);
		}
		return list;
	}
}
