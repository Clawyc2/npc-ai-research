using Verse;
using Verse.AI;

namespace RimWorld;

public static class Toils_Prisoner
{
	public static Toil GotoPrisoner(Pawn pawn, Pawn talkee, PrisonerInteractionMode mode)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			pawn.pather.StartPath(talkee, PathMode.Touch);
		};
		toil.AddFailCondition(delegate
		{
			if (talkee.Destroyed)
			{
				return true;
			}
			if (mode != PrisonerInteractionMode.Execution)
			{
				if (talkee.Incapacitated)
				{
					return true;
				}
				if (talkee.Sleeping())
				{
					return true;
				}
			}
			if (!talkee.IsPrisonerOfColony)
			{
				return true;
			}
			return (talkee.prisoner.interactionMode != mode) ? true : false;
		});
		toil.defaultCompleteMode = ToilCompleteMode.PatherArrival;
		return toil;
	}

	public static Toil ConvincePrisoner(Pawn pawn, Pawn Talkee)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			if (!pawn.talker.TrySpeakTo(pawn.jobs.curJob.def.speechToGive, Talkee))
			{
				pawn.jobs.curDriver.BeginNextToil();
			}
			else
			{
				pawn.skills.Learn(SkillDefOf.Social, 50f);
			}
		};
		toil.defaultCompleteMode = ToilCompleteMode.Delay;
		toil.defaultDuration = 350;
		return toil;
	}

	public static Toil SetPrisonerLastInteractTime(TargetIndex ind)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn pawn = (Pawn)toil.actor.jobs.curJob.GetTarget(ind).Thing;
			if (pawn.prisoner != null)
			{
				pawn.prisoner.lastWardenVisitTime = Find.TickManager.tickCount;
			}
		};
		toil.defaultCompleteMode = ToilCompleteMode.Instant;
		return toil;
	}

	public static Toil TryRecruitPrisoner(TargetIndex ind)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Pawn pawn = (Pawn)actor.jobs.curJob.GetTarget(ind).Thing;
			if (!pawn.Destroyed && !pawn.Incapacitated && pawn.IsPrisonerOfColony && !pawn.Sleeping() && pawn.prisoner.tryRecruit)
			{
				Speech speech = new Speech
				{
					specialEffect = SpeechEffect.TryRecruit
				};
				actor.talker.TrySpeakTo(speech, pawn);
			}
		};
		toil.defaultCompleteMode = ToilCompleteMode.Delay;
		toil.defaultDuration = 100;
		return toil;
	}
}
