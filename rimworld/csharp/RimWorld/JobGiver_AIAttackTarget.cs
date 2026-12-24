using Verse;
using Verse.AI;

namespace RimWorld;

public class JobGiver_AIAttackTarget : JobGiver_AIFightBase
{
	protected override bool TryFindFightDestination(Pawn pawn, out IntVec3 dest)
	{
		CastPositionRequest newReq = default(CastPositionRequest);
		newReq.caster = pawn;
		newReq.target = pawn.MindState.enemyTarget;
		newReq.verb = pawn.equipment.primary.verb;
		newReq.maxRangeFromTarget = pawn.equipment.primary.verb.verbProps.range;
		newReq.wantCoverFromTarget = true;
		return CastPositionFinder.TryFindCastPosition(newReq, out dest);
	}
}
