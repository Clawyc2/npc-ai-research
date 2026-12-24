using Verse;

namespace RimWorld;

public class StoryWatcher_RampUp : Saveable
{
	private const int UpdateInterval = 5000;

	private const float UpdateIntervalAsDayFraction = 0.25f;

	private const float ShortFactor_GameStartGraceDays = 50f;

	private const float ShortFactor_DaysToDouble = 80f;

	private const float LongFactor_GameStartGraceDays = 120f;

	private const float LongFactor_DaysToDouble = 150f;

	private float shortTermFactor = 1f;

	private float longTermFactor = 1f;

	public float TotalThreatPointsFactor => shortTermFactor * longTermFactor;

	public float ShortTermFactor => shortTermFactor;

	public float LongTermFactor => longTermFactor;

	public void Notify_ColonistIncappedOrKilled(Pawn p)
	{
		float num = shortTermFactor - 1f;
		float num2 = longTermFactor - 1f;
		switch (Find.ListerPawns.FreeColonistsCount)
		{
		case 0:
			num *= 0f;
			num2 *= 0f;
			break;
		case 1:
			num *= 0f;
			num2 *= 0f;
			break;
		case 2:
			num *= 0f;
			num2 *= 0.5f;
			break;
		case 3:
			num *= 0f;
			num2 *= 0.75f;
			break;
		case 4:
			num *= 0.15f;
			num2 *= 0.8f;
			break;
		case 5:
			num *= 0.25f;
			num2 *= 0.9f;
			break;
		case 6:
			num *= 0.5f;
			num2 *= 1f;
			break;
		case 7:
			num *= 0.5f;
			num2 *= 1f;
			break;
		default:
			num *= 0.5f;
			num2 *= 1f;
			break;
		}
		shortTermFactor = 1f + num;
		longTermFactor = 1f + num2;
	}

	public void RampUpWatcherTick()
	{
		if (Find.TickManager.tickCount % 5000 == 0)
		{
			if ((float)GenDate.DaysPassed >= 50f)
			{
				shortTermFactor += 0.003125f;
			}
			if ((float)GenDate.DaysPassed >= 120f)
			{
				longTermFactor += 0.0016666667f;
			}
		}
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref shortTermFactor, "shortTermFactor", 0f);
		Scribe_Values.LookValue(ref longTermFactor, "longTermFactor", 0f);
	}
}
