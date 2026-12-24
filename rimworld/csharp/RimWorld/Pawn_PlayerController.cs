using System;
using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class Pawn_PlayerController : Saveable
{
	public Pawn pawn;

	public Drafter drafter;

	public Queue<Job> jobQueue = new Queue<Job>();

	public bool Drafted
	{
		get
		{
			if (drafter == null)
			{
				return false;
			}
			return drafter.Drafted;
		}
		set
		{
			drafter.Drafted = value;
		}
	}

	public Pawn_PlayerController(Pawn pawn)
	{
		this.pawn = pawn;
		drafter = new Drafter(pawn);
	}

	public void ExposeData()
	{
		Scribe_Deep.LookDeep(ref drafter, "drafter", pawn);
	}

	public void QueueJob(Job newJob)
	{
		if (newJob == null)
		{
			Log.Error("Cannot queue null job");
		}
		else
		{
			jobQueue.Enqueue(newJob);
		}
	}

	public void PlayerControllerTick()
	{
		drafter.DrafterTick();
	}

	public void TakeOrderedJob(Job newJob)
	{
		if (pawn.HasAttachment(EntityType.Fire))
		{
			return;
		}
		GenJob.ValidateJob(newJob);
		if (newJob.def == JobDefOf.Goto)
		{
			newJob.targetA.Loc = BestGotoDestNear(newJob.targetA.Loc, pawn);
		}
		if (newJob.def == JobDefOf.Wait)
		{
			newJob.targetA = new TargetPack(BestGotoDestNear(pawn.Position, pawn));
			if (newJob.targetA.Loc != pawn.Position)
			{
				newJob.def = JobDefOf.Goto;
			}
		}
		if (pawn.Faction == Faction.OfColony)
		{
			if (newJob.def == JobDefOf.AttackMelee || newJob.def == JobDefOf.AttackStatic)
			{
				MoteMaker.ThrowFeedback(newJob.targetA.Loc, "FeedbackAttack");
			}
			if (newJob.def == JobDefOf.Goto)
			{
				MoteMaker.ThrowFeedback(newJob.targetA.Loc, "FeedbackGoto");
			}
			if (newJob.def == JobDefOf.Equip)
			{
				MoteMaker.ThrowFeedback(newJob.targetA.Loc, "FeedbackEquip");
			}
		}
		if (pawn.jobs.curJob == null || !pawn.jobs.curJob.JobIsSameAs(newJob))
		{
			pawn.stances.CancelActionIfPossible();
			Find.PawnDestinationManager.UnreserveAllFor(pawn);
			if (newJob.def == JobDefOf.Goto)
			{
				Find.PawnDestinationManager.ReserveDestinationFor(pawn, newJob.targetA.Loc);
			}
			pawn.thinker.GetThinkNode<JobGiver_Orders>().QueueJob(newJob);
			if (pawn.jobs.curJob != null)
			{
				pawn.jobs.curDriver.EndJobWith(JobCondition.ForcedInterrupt);
			}
		}
	}

	private IntVec3 BestGotoDestNear(IntVec3 root, Pawn searcher)
	{
		Predicate<IntVec3> predicate = (IntVec3 sq) => !Find.PawnDestinationManager.DestinationIsReserved(sq, searcher) && sq.Standable() && searcher.CanReach(sq, PathMode.OnSquare);
		if (predicate(root))
		{
			return root;
		}
		int num = 1;
		IntVec3 result = default(IntVec3);
		float num2 = -1000f;
		bool flag = false;
		while (true)
		{
			IntVec3 intVec = root + GenRadial.RadialPattern[num];
			if (predicate(intVec))
			{
				float num3 = CoverUtility.SimpleCoverScoreAt(intVec);
				if (num3 > num2)
				{
					num2 = num3;
					result = intVec;
					flag = true;
				}
			}
			if (num >= 8 && flag)
			{
				break;
			}
			num++;
		}
		return result;
	}
}
