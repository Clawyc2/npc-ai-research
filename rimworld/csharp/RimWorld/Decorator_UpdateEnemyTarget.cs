using Verse;
using Verse.AI;

namespace RimWorld;

internal class Decorator_UpdateEnemyTarget : ThinkNode
{
	private float targetAcquireRadius = 56f;

	private float targetKeepRadius = 65f;

	private int targetKeepAfterAttackMaxTicks = 1000;

	public override JobPackage TryIssueJobPackage(Pawn pawn)
	{
		Thing thing = pawn.MindState.enemyTarget;
		if (thing != null)
		{
			if (thing.Destroyed || Find.TickManager.tickCount - pawn.MindState.lastEngageTargetTick > targetKeepAfterAttackMaxTicks || !pawn.CanReach(thing, PathMode.Touch) || (pawn.Position - thing.Position).LengthHorizontalSquared > targetKeepRadius * targetKeepRadius)
			{
				thing = null;
			}
			if (thing is Pawn pawn2 && pawn2.Incapacitated)
			{
				thing = null;
			}
		}
		if (thing == null)
		{
			thing = GenAI.BestShootTarget(pawn.Position, pawn, null, targetAcquireRadius, 0f, needsLOStoPawns: true, needsLOStoNonPawns: false, requireReachable: true, pawn.equipment.primary == null || !pawn.equipment.primary.def.verb.ai_IsIncendiary);
			if (thing != null)
			{
				pawn.MindState.Notify_EngagedTarget();
				Find.SquadBrianManager.SquadBrainFor(pawn)?.Notify_PawnAcquiredTarget(pawn, thing);
			}
		}
		else
		{
			Thing thing2 = GenAI.BestShootTarget(pawn.Position, pawn, null, targetAcquireRadius, 0f, needsLOStoPawns: true, needsLOStoNonPawns: true, requireReachable: true, pawn.equipment.primary == null || !pawn.equipment.primary.def.verb.ai_IsIncendiary);
			if (thing2 != null && thing2 != thing)
			{
				pawn.MindState.Notify_EngagedTarget();
				thing = thing2;
			}
		}
		pawn.MindState.enemyTarget = thing;
		return null;
	}
}
