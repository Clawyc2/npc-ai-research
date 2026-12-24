using Verse;
using Verse.AI;

namespace RimWorld;

public class JobGiver_AIDefendPoint : JobGiver_AIFightBase
{
	protected override bool TryFindFightDestination(Pawn pawn, out IntVec3 dest)
	{
		CastPositionRequest newReq = default(CastPositionRequest);
		newReq.caster = pawn;
		newReq.target = pawn.MindState.enemyTarget;
		newReq.verb = pawn.equipment.primary.verb;
		newReq.maxRangeFromTarget = 9999f;
		newReq.defendHome = pawn.MindState.duty.location;
		newReq.maxRangeFromFlag = pawn.MindState.duty.defendRadius;
		newReq.wantCoverFromTarget = true;
		return CastPositionFinder.TryFindCastPosition(newReq, out dest);
	}
}
