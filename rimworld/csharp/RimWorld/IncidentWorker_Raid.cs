using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld.SquadAI;
using Verse;

namespace RimWorld;

public abstract class IncidentWorker_Raid : IncidentWorker
{
	protected abstract bool TryResolveRaidFaction(IncidentParms parms);

	protected abstract void ResolveRaidStyle(IncidentParms parms);

	protected abstract string GetGameEventText(IncidentParms parms);

	protected abstract GameEventType GetGameEventType();

	protected abstract StateGraph GetSquadBrainStateGraph(ref IncidentParms parms);

	protected virtual void ResolveRaidPoints(IncidentParms parms)
	{
		if (!(parms.threatPoints > 0f))
		{
			parms.threatPoints = Rand.Range(50, 300);
		}
	}

	protected virtual void ResolveRaidArriveMode(IncidentParms parms)
	{
		if (parms.raidArrivalMode != 0)
		{
			return;
		}
		if (parms.faction.def.techLevel < TechLevel.Spacer)
		{
			parms.raidArrivalMode = PawnsArriveMode.EdgeWalkIn;
		}
		else if (parms.raidStyle == RaidStyle.ImmediateAttack)
		{
			float value = Rand.Value;
			if (value < 0.35f)
			{
				parms.raidArrivalMode = PawnsArriveMode.CenterDrop;
			}
			else if (value < 0.6f)
			{
				parms.raidArrivalMode = PawnsArriveMode.EdgeDrop;
			}
			else
			{
				parms.raidArrivalMode = PawnsArriveMode.EdgeWalkIn;
			}
		}
		else if (parms.raidStyle == RaidStyle.StageThenAttack)
		{
			if (Rand.Value < 0.5f)
			{
				parms.raidArrivalMode = PawnsArriveMode.EdgeDrop;
			}
			else
			{
				parms.raidArrivalMode = PawnsArriveMode.EdgeWalkIn;
			}
		}
		else if (parms.raidStyle == RaidStyle.Siege)
		{
			if (Rand.Value < 0.5f)
			{
				parms.raidArrivalMode = PawnsArriveMode.EdgeDrop;
			}
			else
			{
				parms.raidArrivalMode = PawnsArriveMode.EdgeWalkIn;
			}
		}
	}

	protected virtual void ResolveRaidSpawnCenter(IncidentParms parms)
	{
		if (parms.spawnCenter.IsValid)
		{
			return;
		}
		if (parms.raidArrivalMode == PawnsArriveMode.CenterDrop || parms.raidArrivalMode == PawnsArriveMode.EdgeDrop)
		{
			if (parms.raidArrivalMode == PawnsArriveMode.CenterDrop)
			{
				parms.raidPodOpenDelay = 520;
				if (Rand.Value < 0.66f && Find.ListerBuildings.ColonistsHaveBuilding(ThingDef.Named("OrbitalTradeBeacon")))
				{
					parms.spawnCenter = RCellFinder.TradeDropSpot();
				}
				else if (!KingUtility.TryFindGoodRaiderDropSpot_Inside(out parms.spawnCenter))
				{
					parms.raidArrivalMode = PawnsArriveMode.EdgeDrop;
				}
			}
			if (parms.raidArrivalMode == PawnsArriveMode.EdgeDrop)
			{
				parms.raidPodOpenDelay = 140;
				parms.spawnCenter = KingUtility.GoodRaiderDropSpot_Outside();
			}
		}
		else
		{
			parms.spawnCenter = RCellFinder.RandomPawnEntryCell();
		}
	}

	public override bool TryExecute(IncidentParms parms)
	{
		ResolveRaidPoints(parms);
		if (!TryResolveRaidFaction(parms))
		{
			return false;
		}
		ResolveRaidStyle(parms);
		ResolveRaidArriveMode(parms);
		ResolveRaidSpawnCenter(parms);
		switch (parms.raidStyle)
		{
		case RaidStyle.StageThenAttack:
			parms.threatPoints *= 1f;
			break;
		case RaidStyle.ImmediateAttack:
			parms.threatPoints *= 0.9f;
			break;
		case RaidStyle.Siege:
			parms.threatPoints *= 0.7f;
			break;
		}
		switch (parms.raidArrivalMode)
		{
		case PawnsArriveMode.EdgeWalkIn:
			parms.threatPoints *= 1f;
			break;
		case PawnsArriveMode.EdgeDrop:
			parms.threatPoints *= 1f;
			break;
		case PawnsArriveMode.CenterDrop:
			parms.threatPoints *= 0.6f;
			break;
		}
		List<Pawn> list = PawnGroupMaker.GenerateArrivingPawns(parms, parms.faction).ToList();
		TargetPack letterLookTarget = TargetPack.Invalid;
		if (parms.raidArrivalMode == PawnsArriveMode.CenterDrop || parms.raidArrivalMode == PawnsArriveMode.EdgeDrop)
		{
			DropPodUtility.DropThingsNear(parms.spawnCenter, list.Cast<Thing>(), parms.raidPodOpenDelay, canInstaDropDuringInit: true, leaveSlag: true);
			letterLookTarget = parms.spawnCenter;
		}
		else
		{
			foreach (Pawn item in list)
			{
				IntVec3 loc = GenCellFinder.RandomStandableClosewalkCellNear(parms.spawnCenter, 8);
				GenSpawn.Spawn(item, loc);
				letterLookTarget = item;
			}
		}
		string gameEventText = GetGameEventText(parms);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Points = " + parms.threatPoints.ToString("F0"));
		foreach (Pawn item2 in list)
		{
			string text = ((item2.equipment == null || item2.equipment.primary == null) ? "unarmed" : item2.equipment.primary.Label);
			stringBuilder.AppendLine(item2.KindLabel + " - " + text);
		}
		Find.History.AddGameEvent(gameEventText, GetGameEventType(), sendLetter: true, letterLookTarget, stringBuilder.ToString());
		StateGraph squadBrainStateGraph = GetSquadBrainStateGraph(ref parms);
		BrainMaker.MakeNewBrain(parms.faction, squadBrainStateGraph, list);
		Find.ConceptTracker.TeachOpportunity(ConceptDefOf.EquippingWeapons, OpportunityType.Critical);
		return true;
	}
}
