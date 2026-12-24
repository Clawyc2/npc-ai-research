using System;
using System.Linq;
using RimWorld.SquadAI;
using Verse;

namespace RimWorld;

public class IncidentWorker_RaidEnemy : IncidentWorker_Raid
{
	private const int MinPointsForSiege = 350;

	private const float MinPawnThreatPoints = 300f;

	public override bool TryExecute(IncidentParms parms)
	{
		if (base.TryExecute(parms))
		{
			Find.StoryWatcher.statsRecord.numRaidsEnemy++;
			return true;
		}
		return false;
	}

	protected override bool TryResolveRaidFaction(IncidentParms parms)
	{
		if (parms.faction != null)
		{
			return true;
		}
		float maxPoints = parms.threatPoints;
		if (maxPoints <= 0f)
		{
			maxPoints = 999999f;
		}
		parms.faction = Find.FactionManager.AllFactions.Where((Faction fac) => fac.IsHostileToward(Faction.OfColony) && fac.def.CanSpawnFromPoints(maxPoints)).RandomElementByWeight((Faction fac) => fac.def.raidCommonality);
		if (parms.faction == null)
		{
			return false;
		}
		return true;
	}

	protected override void ResolveRaidStyle(IncidentParms parms)
	{
		if (parms.raidStyle != 0)
		{
			return;
		}
		if (parms.threatPoints > 350f && parms.faction.def.canSiege)
		{
			float num = Rand.RangeInclusive(0, 3);
			if (num == 0f || num == 1f)
			{
				parms.raidStyle = RaidStyle.Siege;
			}
			else if (num == 2f)
			{
				parms.raidStyle = RaidStyle.ImmediateAttack;
			}
			else if (num == 3f)
			{
				parms.raidStyle = RaidStyle.StageThenAttack;
			}
		}
		else if (parms.faction.def.canStageAttacks)
		{
			float num = Rand.RangeInclusive(0, 1);
			if (num == 0f)
			{
				parms.raidStyle = RaidStyle.ImmediateAttack;
			}
			else if (num == 1f)
			{
				parms.raidStyle = RaidStyle.StageThenAttack;
			}
		}
		else
		{
			parms.raidStyle = RaidStyle.ImmediateAttack;
		}
	}

	protected override string GetGameEventText(IncidentParms parms)
	{
		string text = null;
		switch (parms.raidArrivalMode)
		{
		case PawnsArriveMode.EdgeWalkIn:
			text = "EnemyRaidWalkIn".Translate(parms.faction.def.pawnsPlural, parms.faction.name);
			break;
		case PawnsArriveMode.EdgeDrop:
			text = "EnemyRaidEdgeDrop".Translate(parms.faction.def.pawnsPlural, parms.faction.name);
			break;
		case PawnsArriveMode.CenterDrop:
			text = "EnemyRaidCenterDrop".Translate(parms.faction.def.pawnsPlural, parms.faction.name);
			break;
		}
		text += "\n\n";
		switch (parms.raidStyle)
		{
		case RaidStyle.StageThenAttack:
			text += "EnemyRaidStageThenAttack".Translate();
			break;
		case RaidStyle.ImmediateAttack:
			text += "EnemyRaidImmediateAttack".Translate();
			break;
		case RaidStyle.Siege:
			text += "EnemyRaidBesiege".Translate();
			break;
		}
		return text;
	}

	protected override GameEventType GetGameEventType()
	{
		return GameEventType.BadUrgent;
	}

	protected override StateGraph GetSquadBrainStateGraph(ref IncidentParms parms)
	{
		switch (parms.raidStyle)
		{
		case RaidStyle.ImmediateAttack:
			return GraphMaker.AssaultColonyGraph(parms.faction);
		case RaidStyle.StageThenAttack:
		{
			IntVec3 stageLoc = RCellFinder.FindSiegePositionFrom(parms.spawnCenter);
			return GraphMaker.StageThenAttackGraph(parms.faction, stageLoc);
		}
		case RaidStyle.Siege:
		{
			IntVec3 siegeSpot = RCellFinder.FindSiegePositionFrom(parms.spawnCenter);
			float num = parms.threatPoints * Rand.Range(0.2f, 0.3f);
			if (num < 60f)
			{
				num = 60f;
			}
			return GraphMaker.SiegeGraph(parms.faction, siegeSpot, num);
		}
		default:
			throw new NotImplementedException();
		}
	}
}
