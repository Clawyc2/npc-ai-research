using Verse;
using Verse.AI;

namespace RimWorld;

public class JobGiver_SelfDefense : ThinkNode_JobGiver
{
	private const float MaxAttackDistance = 3f;

	private const int HarmForgetTime = 400;

	private const int MaxMeleeChaseTicks = 200;

	protected override Job TryGiveTerminalJob(Pawn pawn)
	{
		Pawn closeThreat = pawn.MindState.closeThreat;
		if (closeThreat == null)
		{
			return null;
		}
		if (closeThreat.Destroyed || closeThreat.Incapacitated || pawn.MindState.lastCloseThreatHarmTime - Find.TickManager.tickCount > 400 || (pawn.Position - closeThreat.Position).LengthHorizontalSquared > 9f || !GenSight.LineOfSight(pawn.Position, closeThreat.Position))
		{
			pawn.MindState.closeThreat = null;
			return null;
		}
		if (pawn.story != null && pawn.story.WorkTagIsDisabled(WorkTags.Violent))
		{
			return null;
		}
		Job job = new Job(JobDefOf.AttackMelee, closeThreat);
		job.maxNumMeleeAttacks = 1;
		job.TimeLimit = 200;
		return job;
	}
}
