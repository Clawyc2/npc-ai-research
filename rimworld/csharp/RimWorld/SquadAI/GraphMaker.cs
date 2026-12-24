using Verse;
using Verse.AI;

namespace RimWorld.SquadAI;

public class GraphMaker
{
	public static StateGraph SingleStateGraph(State singleState)
	{
		StateGraph stateGraph = new StateGraph();
		stateGraph.states.Add(singleState);
		return stateGraph;
	}

	public static StateGraph AssaultColonyGraph(Faction faction)
	{
		StateGraph stateGraph = new StateGraph();
		State_AssaultColony state_AssaultColony = new State_AssaultColony();
		stateGraph.states.Add(state_AssaultColony);
		State_ExitMapAnywhere state_ExitMapAnywhere = new State_ExitMapAnywhere();
		stateGraph.states.Add(state_ExitMapAnywhere);
		if (faction.def.humanoidFaction)
		{
			Transition transition = new Transition(state_AssaultColony, state_ExitMapAnywhere);
			transition.preActions.Add(new TransitionAction_Message("MessageRaidersGivenUpLeaving".Translate(faction.def.pawnsPlural.CapitalizeFirst(), faction.name)));
			transition.triggers.Add(new Trigger_TicksPassed(16000));
			stateGraph.transitions.Add(transition);
			Transition transition2 = new Transition(state_AssaultColony, state_ExitMapAnywhere);
			transition2.preActions.Add(new TransitionAction_Message("MessageRaidersSatisfiedLeaving".Translate(faction.def.pawnsPlural.CapitalizeFirst(), faction.name)));
			float desiredDamageAmount = new FloatRange(0.15f, 0.35f).RandomInRange * (float)Find.StoryWatcher.watcherWealth.HealthTotal;
			transition2.triggers.Add(new Trigger_ColonyDamageTaken(desiredDamageAmount));
			stateGraph.transitions.Add(transition2);
			State_Kidnap state_Kidnap = new State_Kidnap();
			stateGraph.states.Add(state_Kidnap);
			Transition transition3 = new Transition(state_AssaultColony, state_Kidnap);
			transition3.preActions.Add(new TransitionAction_Message("MessageRaidersKidnapping".Translate(faction.def.pawnsPlural.CapitalizeFirst(), faction.name)));
			transition3.triggers.Add(new Trigger_KidnapVictimsPresent());
			stateGraph.transitions.Add(transition3);
		}
		Transition transition4 = new Transition(state_AssaultColony, state_ExitMapAnywhere);
		transition4.preActions.Add(new TransitionAction_Message("MessageRaidersLeaving".Translate(faction.def.pawnsPlural.CapitalizeFirst(), faction.name)));
		transition4.triggers.Add(new Trigger_BecameColonyAlly());
		stateGraph.transitions.Add(transition4);
		return stateGraph;
	}

	public static StateGraph StageThenAttackGraph(Faction faction, IntVec3 stageLoc)
	{
		StateGraph stateGraph = new StateGraph();
		State_Stage source = (State_Stage)(stateGraph.StartingState = new State_Stage(stageLoc));
		State target = stateGraph.AttachSubgraph(AssaultColonyGraph(faction));
		int tickLimit = Rand.Range(5000, 15000);
		Transition transition = new Transition(source, target);
		transition.preActions.Add(new TransitionAction_Message("MessageRaidersBeginningAssault".Translate(faction.def.pawnsPlural.CapitalizeFirst(), faction.name), MessageSound.SeriousAlert));
		transition.triggers.Add(new Trigger_TicksPassed(tickLimit));
		stateGraph.transitions.Add(transition);
		return stateGraph;
	}

	public static StateGraph SiegeGraph(Faction faction, IntVec3 siegeSpot, float blueprintPoints)
	{
		StateGraph stateGraph = new StateGraph();
		State_Travel source = (State_Travel)(stateGraph.StartingState = new State_Travel(siegeSpot));
		State_Siege state_Siege = new State_Siege(siegeSpot, blueprintPoints);
		stateGraph.states.Add(state_Siege);
		State target = stateGraph.AttachSubgraph(AssaultColonyGraph(faction));
		Transition transition = new Transition(source, state_Siege);
		transition.triggers.Add(new Trigger_Memo("TravelArrived"));
		stateGraph.transitions.Add(transition);
		Transition transition2 = new Transition(state_Siege, target);
		transition2.preActions.Add(new TransitionAction_Message("MessageSiegersAssaulting".Translate(faction.def.pawnsPlural, faction), MessageSound.SeriousAlert));
		transition2.triggers.Add(new Trigger_Memo("NoBuilders"));
		transition2.triggers.Add(new Trigger_Memo("NoArtillery"));
		transition2.triggers.Add(new Trigger_FractionPawnsLost(0.3f));
		stateGraph.transitions.Add(transition2);
		return stateGraph;
	}

	public static StateGraph TravelAndExitGraph(IntVec3 travelDest)
	{
		StateGraph stateGraph = new StateGraph();
		State source = (stateGraph.StartingState = stateGraph.AttachSubgraph(TravelStatePairGraph(travelDest)));
		State_ExitMapNearest state_ExitMapNearest = new State_ExitMapNearest();
		stateGraph.states.Add(state_ExitMapNearest);
		Transition transition = new Transition(source, state_ExitMapNearest);
		transition.triggers.Add(new Trigger_Memo("TravelArrived"));
		stateGraph.transitions.Add(transition);
		return stateGraph;
	}

	private static StateGraph TravelStatePairGraph(IntVec3 travelDest)
	{
		StateGraph stateGraph = new StateGraph();
		State_Travel state_Travel = (State_Travel)(stateGraph.StartingState = new State_Travel(travelDest));
		State_DefendPoint state_DefendPoint = new State_DefendPoint();
		stateGraph.states.Add(state_DefendPoint);
		Transition transition = new Transition(state_Travel, state_DefendPoint);
		transition.triggers.Add(new Trigger_PawnHarmed());
		transition.preActions.Add(new TransitionAction_SetDefendLocalGroup());
		stateGraph.transitions.Add(transition);
		Transition transition2 = new Transition(state_DefendPoint, state_Travel);
		transition2.triggers.Add(new Trigger_TicksPassed(5000));
		stateGraph.transitions.Add(transition2);
		Transition transition3 = new Transition(state_DefendPoint, state_DefendPoint);
		transition3.triggers.Add(new Trigger_PawnHarmed());
		stateGraph.transitions.Add(transition3);
		return stateGraph;
	}

	public static StateGraph VisitColonyGraph(Faction faction, IntVec3 chillSpot)
	{
		StateGraph stateGraph = new StateGraph();
		State source = stateGraph.AttachSubgraph(TravelStatePairGraph(chillSpot));
		State_DefendPoint state_DefendPoint = new State_DefendPoint(chillSpot);
		stateGraph.states.Add(state_DefendPoint);
		State target = stateGraph.AttachSubgraph(TravelStatePairGraph(IntVec3.Invalid));
		Transition transition = new Transition(source, state_DefendPoint);
		transition.triggers.Add(new Trigger_Memo("TravelArrived"));
		stateGraph.transitions.Add(transition);
		Transition transition2 = new Transition(state_DefendPoint, target);
		transition2.preActions.Add(new TransitionAction_Message("VisitorsLeaving".Translate(faction.name)));
		transition2.triggers.Add(new Trigger_TicksPassed(Rand.Range(8000, 22000)));
		stateGraph.transitions.Add(transition2);
		return stateGraph;
	}

	public static StateGraph MechanoidsDefendShipGraph(Thing shipPart, float defendRadius)
	{
		StateGraph stateGraph = new StateGraph();
		if (!GenCellFinder.TryFindRandomMapCellNearWith(shipPart.Position, 5, (IntVec3 c) => c.Standable() && c.CanReach(shipPart, PathMode.Touch, RegionTraverseParameters.For(TraverseMode.PassDoors)), out var foundSq))
		{
			Log.Error("Found no place for mechanoids to defend " + shipPart);
			return AssaultColonyGraph(shipPart.Faction);
		}
		State_DefendPoint state_DefendPoint = new State_DefendPoint(foundSq);
		state_DefendPoint.defendRadius = defendRadius;
		stateGraph.StartingState = state_DefendPoint;
		State target = stateGraph.AttachSubgraph(AssaultColonyGraph(shipPart.Faction));
		Transition transition = new Transition(state_DefendPoint, target);
		transition.triggers.Add(new Trigger_ThingDamageTaken(shipPart, 0.5f));
		transition.triggers.Add(new Trigger_Memo("AssaultColony"));
		stateGraph.transitions.Add(transition);
		return stateGraph;
	}

	public static StateGraph AssistColonyGraph(Faction faction, IntVec3 fallbackLocation)
	{
		StateGraph stateGraph = new StateGraph();
		State_HuntEnemies state_HuntEnemies = new State_HuntEnemies(fallbackLocation);
		stateGraph.states.Add(state_HuntEnemies);
		State target = stateGraph.AttachSubgraph(TravelStatePairGraph(IntVec3.Invalid));
		Transition transition = new Transition(state_HuntEnemies, target);
		transition.preActions.Add(new TransitionAction_Message("MessageFriendlyFightersLeaving".Translate(faction.def.pawnsPlural.CapitalizeFirst(), faction.name)));
		transition.triggers.Add(new Trigger_TicksPassed(16000));
		stateGraph.transitions.Add(transition);
		return stateGraph;
	}
}
