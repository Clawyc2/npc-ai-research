using Verse;

namespace RimWorld;

public class Pawn_TalkTracker : Saveable
{
	public const float MaxTalkRange = 5f;

	public const int MinPreferredTalkInterval = 350;

	protected const float IncidentalSpeechChancePerTick = 0.0025f;

	private Pawn pawn;

	public int lastTalkTime = -9999;

	public Pawn_TalkTracker(Pawn pawn)
	{
		this.pawn = pawn;
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref lastTalkTime, "lastTalkTime", -9999);
	}

	public void TalkTrackerTick()
	{
		if (Rand.Value < 0.0025f)
		{
			TryIncidentalSocialSpeech();
		}
	}

	public bool TryIncidentalSocialSpeech()
	{
		if (Find.TickManager.tickCount < lastTalkTime + 350 || pawn.Incapacitated || !pawn.RaceProps.humanoid)
		{
			return false;
		}
		foreach (Pawn item in Find.ListerPawns.PawnsInFaction(pawn.Faction).InRandomOrder())
		{
			if (item != pawn)
			{
				Speech speech = new Speech();
				speech.thoughtToGive = ThoughtDef.Named("SocialTalk");
				if (pawn.talker.TrySpeakTo(speech, item))
				{
					pawn.skills.Learn(SkillDefOf.Social, 4f);
					return true;
				}
			}
		}
		return false;
	}

	public bool TrySpeakTo(Speech speech, Pawn talkee)
	{
		if ((pawn.Position - talkee.Position).LengthHorizontalSquared > 25f)
		{
			return false;
		}
		if (!GenSight.LineOfSight(pawn.Position, talkee.Position, skipFirstSquare: true))
		{
			return false;
		}
		if (talkee.Sleeping() || pawn.Sleeping())
		{
			return false;
		}
		if (talkee.Incapacitated || pawn.Incapacitated)
		{
			return false;
		}
		if (!talkee.healthTracker.IsCapableOf(PawnActivity.Talking) || !pawn.healthTracker.IsCapableOf(PawnActivity.Talking))
		{
			return false;
		}
		if (speech.thoughtToGive != null && talkee.psychology != null)
		{
			Thought thought = new Thought(speech.thoughtToGive);
			thought.strength = SkillNeedDef.Named("SocialImpact").FactorFor(pawn);
			talkee.psychology.thoughts.TryGainThought(thought);
		}
		if (speech.specialEffect == SpeechEffect.TryRecruit && talkee.JailerFaction == pawn.Faction)
		{
			talkee.prisoner.TryRecruitBy(pawn);
		}
		MoteMaker.MakeSpeechOverlay(pawn);
		lastTalkTime = Find.TickManager.tickCount;
		return true;
	}
}
