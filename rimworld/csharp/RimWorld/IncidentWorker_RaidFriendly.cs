using System.Collections.Generic;
using System.Linq;
using RimWorld.SquadAI;
using Verse;
using Verse.AI;

namespace RimWorld;

public class IncidentWorker_RaidFriendly : IncidentWorker_Raid
{
	public override bool StorytellerCanUseNow()
	{
		return Find.ListerPawns.PawnsHostileToColony.Where((Pawn p) => !p.Incapacitated && (p.MindState.Sanity == SanityState.Normal || p.MindState.Sanity == SanityState.Psychotic)).Sum((Pawn p) => p.kindDef.pointsCost) > 120f;
	}

	protected override bool TryResolveRaidFaction(IncidentParms parms)
	{
		if (parms.faction != null)
		{
			return true;
		}
		IEnumerable<Faction> hostileFactions = Find.ListerPawns.PawnsHostileToColony.Select((Pawn p) => p.Faction).Distinct();
		if (!hostileFactions.Any())
		{
			hostileFactions = Find.FactionManager.AllFactions.Where((Faction fac) => fac.IsHostileToward(Faction.OfColony));
		}
		IEnumerable<Faction> source = Find.FactionManager.AllFactions.Where((Faction fac) => fac != Faction.OfColony && !fac.def.hidden && fac.GoodwillWith(Faction.OfColony) > 0f && hostileFactions.Any((Faction hosFac) => hosFac.IsHostileToward(fac)));
		if (!source.Any())
		{
			source = Find.FactionManager.AllFactions.Where((Faction fac) => fac != Faction.OfColony && !fac.def.hidden && !fac.IsHostileToward(Faction.OfColony) && hostileFactions.Any((Faction hosFac) => hosFac.IsHostileToward(fac)));
		}
		if (!source.Any())
		{
			return false;
		}
		parms.faction = source.RandomElementByWeight((Faction fac) => fac.ColonyGoodwill + 120.00001f);
		return true;
	}

	protected override void ResolveRaidStyle(IncidentParms parms)
	{
		if (parms.raidStyle == RaidStyle.Undecided)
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
			text = "FriendlyRaidWalkIn".Translate(parms.faction.def.pawnsPlural, parms.faction.name);
			break;
		case PawnsArriveMode.EdgeDrop:
			text = "FriendlyRaidEdgeDrop".Translate(parms.faction.def.pawnsPlural, parms.faction.name);
			break;
		case PawnsArriveMode.CenterDrop:
			text = "FriendlyRaidCenterDrop".Translate(parms.faction.def.pawnsPlural, parms.faction.name);
			break;
		}
		text += "\n\n";
		switch (parms.raidStyle)
		{
		case RaidStyle.StageThenAttack:
			text += "FriendlyRaidStageThenAttack".Translate();
			break;
		case RaidStyle.ImmediateAttack:
			text += "FriendlyRaidImmediateAttack".Translate();
			break;
		case RaidStyle.Siege:
			text += "FriendlyRaidBesiege".Translate();
			break;
		}
		return text;
	}

	protected override GameEventType GetGameEventType()
	{
		return GameEventType.BadNonUrgent;
	}

	protected override StateGraph GetSquadBrainStateGraph(ref IncidentParms parms)
	{
		IntVec3 fallbackLocation = RCellFinder.RandomChillNearColonySpot(parms.spawnCenter);
		return GraphMaker.AssistColonyGraph(parms.faction, fallbackLocation);
	}
}
