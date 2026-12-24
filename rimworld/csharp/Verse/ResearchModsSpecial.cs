namespace Verse;

public static class ResearchModsSpecial
{
	public static void GunTurretCooling()
	{
		DefDatabase<ThingDef>.GetNamed("Gun_TurretImprovised").verb.burstShotCount = 4;
	}
}
