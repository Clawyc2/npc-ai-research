using Verse;

namespace RimWorld.SquadAI;

public class TransitionAction_SetDefendLocalGroup : TransitionAction
{
	public override void DoAction(Transition trans)
	{
		State_DefendPoint state_DefendPoint = (State_DefendPoint)trans.target;
		state_DefendPoint.defendPoint = state_DefendPoint.brain.ownedPawns.RandomElement().Position;
	}
}
