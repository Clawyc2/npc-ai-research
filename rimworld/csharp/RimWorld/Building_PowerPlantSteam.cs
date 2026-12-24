using Verse;

namespace RimWorld;

internal class Building_PowerPlantSteam : Building_PowerPlant
{
	private IntermittentSteamSprayer steamSprayer;

	private SteamGeyser geyser;

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		steamSprayer = new IntermittentSteamSprayer(this);
	}

	public override void Tick()
	{
		base.Tick();
		if (geyser == null)
		{
			geyser = (SteamGeyser)Find.ThingGrid.ThingAt(base.Position, EntityType.SteamGeyser);
		}
		if (geyser != null)
		{
			geyser.harvester = this;
			steamSprayer.SteamSprayerTick();
		}
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		base.Destroy(mode);
		if (geyser != null)
		{
			geyser.harvester = null;
		}
	}
}
