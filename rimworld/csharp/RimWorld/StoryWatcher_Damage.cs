using Verse;

namespace RimWorld;

public class StoryWatcher_Damage : Saveable
{
	private const int UpdateInterval = 2000;

	private const float ColonistDamageFactor = 5f;

	private const float DamageFallPerInterval = 70f;

	public const float MaxRecentDamage = 8000f;

	private const float SeriousDamageThreshold = 7500f;

	private float everDamage;

	private float recentDamage;

	private int lastSeriousDamageTick;

	public float DamageTakenEver => everDamage;

	public float DamageTakenRecently => recentDamage;

	public float DaysSinceSeriousDamage => Find.TickManager.tickCount.TicksToDays() - lastSeriousDamageTick.TicksToDays();

	public void Notify_DamageTaken(Thing damagee, DamageInfo dinfo)
	{
		if (dinfo.Def.harmsHealth && damagee.Faction == Faction.OfColony)
		{
			float num = dinfo.Amount;
			if (damagee.def.eType == EntityType.Pawn && damagee.def.race.humanoid)
			{
				num *= 5f;
			}
			recentDamage += num;
			everDamage += num;
			if (recentDamage > 8000f)
			{
				recentDamage = 8000f;
			}
			if (recentDamage >= 7500f)
			{
				lastSeriousDamageTick = Find.TickManager.tickCount;
			}
		}
	}

	public void DamageWatcherTick()
	{
		if (Find.TickManager.tickCount % 2000 == 0)
		{
			recentDamage -= 70f;
			if (recentDamage < 0f)
			{
				recentDamage = 0f;
			}
		}
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref everDamage, "everDamage", 0f);
		Scribe_Values.LookValue(ref recentDamage, "recentDamage", 0f);
		Scribe_Values.LookValue(ref lastSeriousDamageTick, "lastSeriousDamageTick", 0);
	}
}
