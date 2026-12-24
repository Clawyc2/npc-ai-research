using Verse;

namespace RimWorld;

public class Pawn_PrisonerTracker : Saveable
{
	private Pawn pawn;

	public bool getsFood = true;

	public bool tryRecruit;

	public bool doctorsCare = true;

	public bool getsMedicine;

	public PrisonerInteractionMode interactionMode;

	public int lastWardenVisitTime = -9999;

	public int MinInteractionInterval = 5000;

	public bool ScheduledForInteraction
	{
		get
		{
			if (interactionMode == PrisonerInteractionMode.NoInteraction)
			{
				return false;
			}
			return lastWardenVisitTime < Find.TickManager.tickCount - MinInteractionInterval;
		}
	}

	public float RecruitDifficulty => pawn.kindDef.recruitDifficulty;

	public bool Secure
	{
		get
		{
			if (pawn.MindState.Sanity != 0)
			{
				return false;
			}
			if (pawn.jobs.curJob != null && pawn.jobs.curJob.exitMapOnArrival)
			{
				return false;
			}
			return true;
		}
	}

	public Pawn_PrisonerTracker()
	{
	}

	public Pawn_PrisonerTracker(Pawn pawn)
	{
		this.pawn = pawn;
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref interactionMode, "interactionMode", PrisonerInteractionMode.NoInteraction);
		Scribe_Values.LookValue(ref getsFood, "getsFood", defaultValue: false);
		Scribe_Values.LookValue(ref tryRecruit, "attemptRecruit", defaultValue: false);
		Scribe_Values.LookValue(ref doctorsCare, "doctorsCare", defaultValue: false);
		Scribe_Values.LookValue(ref getsMedicine, "getsMedicine", defaultValue: false);
		Scribe_Values.LookValue(ref lastWardenVisitTime, "lastInteractionTime", 0);
	}

	public void PrisonerTrackerTick()
	{
	}

	public bool TryRecruitBy(Pawn recruiter)
	{
		if (pawn.psychology.CurMood < RecruitDifficulty)
		{
			Messages.Message("MessageRecruitFailBecauseLoyalty".Translate(recruiter.Nickname, pawn), MessageSound.Silent);
			return false;
		}
		float num = 1f - pawn.kindDef.recruitDifficulty / 100f;
		float num2 = SkillNeedDef.Named("RecruitChance").FactorFor(recruiter);
		float num3 = pawn.psychology.CurMood / 100f;
		float efficiency = recruiter.healthTracker.GetEfficiency(PawnActivity.Talking);
		float num4 = num * num2 * num3 * efficiency;
		if (num4 < 0.011f)
		{
			num4 = 0.011f;
		}
		if (DebugSettings.instantRecruit)
		{
			num4 = 1f;
		}
		string text = (num4 * 100f).ToString("##0") + "%";
		if (Rand.Value <= num4)
		{
			Find.History.AddGameEvent("MessageRecruitSuccess".Translate(recruiter, pawn, text), GameEventType.Good, sendLetter: true, pawn, string.Empty);
			pawn.SetJailerFaction(null);
			if (pawn.Faction != recruiter.Faction)
			{
				pawn.ChangePawnFactionTo(recruiter.Faction);
			}
			return true;
		}
		Messages.Message("MessageRecruitFail".Translate(recruiter, pawn, text), MessageSound.Negative);
		return false;
	}
}
