using Verse;

namespace RimWorld;

internal class SteamGeyser : Thing
{
	private IntermittentSteamSprayer steamSprayer;

	public Building harvester;

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		steamSprayer = new IntermittentSteamSprayer(this);
	}

	public override void Tick()
	{
		if (harvester == null)
		{
			steamSprayer.SteamSprayerTick();
		}
	}
}
