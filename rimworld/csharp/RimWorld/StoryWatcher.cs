using System.Text;
using Verse;

namespace RimWorld;

public class StoryWatcher : Saveable
{
	private const int TickMod = 15612;

	private const int CheckInterval = 426;

	public StatsRecord statsRecord = new StatsRecord();

	public StoryState storyState = new StoryState();

	public StoryWatcher_Fire watcherFire = new StoryWatcher_Fire();

	public StoryWatcher_Strength watcherStrength = new StoryWatcher_Strength();

	public StoryWatcher_Danger watcherDanger = new StoryWatcher_Danger();

	public StoryWatcher_Wealth watcherWealth = new StoryWatcher_Wealth();

	public StoryWatcher_Damage watcherDamage = new StoryWatcher_Damage();

	public StoryWatcher_RampUp watcherRampUp = new StoryWatcher_RampUp();

	public string DebugReadout
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Watcher: ");
			stringBuilder.AppendLine("  FireAmount: " + watcherFire.FireAmount.ToString("####0.00"));
			if (watcherFire.LargeFireDangerPresent)
			{
				stringBuilder.AppendLine("    Fire danger present");
			}
			stringBuilder.AppendLine("  Strength: " + watcherStrength.StrengthRating.ToString("####0.00"));
			stringBuilder.AppendLine("  Danger: " + watcherDanger.DangerRating);
			stringBuilder.AppendLine("  Damage: " + watcherDamage.DamageTakenRecently);
			stringBuilder.AppendLine("  Wealth: " + watcherWealth.WealthTotal);
			stringBuilder.AppendLine("  RampUp: " + watcherRampUp.TotalThreatPointsFactor);
			return stringBuilder.ToString();
		}
	}

	public void StoryWatcherTick()
	{
		if ((Find.TickManager.tickCount + 15612) % 426 == 0)
		{
			watcherFire.UpdateObservations();
		}
		watcherDamage.DamageWatcherTick();
		watcherRampUp.RampUpWatcherTick();
	}

	public void ExposeData()
	{
		Scribe_Deep.LookDeep(ref statsRecord, "statsRecord");
		Scribe_Deep.LookDeep(ref storyState, "storyState");
		Scribe_Deep.LookDeep(ref watcherDamage, "watcherDamage");
		Scribe_Deep.LookDeep(ref watcherRampUp, "watcherRampUp");
	}
}
