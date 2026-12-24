namespace Verse;

public class DamageTypeDef : Def
{
	public bool externalViolence;

	public bool hasForcefulImpact = true;

	public bool harmsHealth = true;

	public bool makesBlood = true;

	public float incapChanceMultiplier = 1f;

	public bool interruptJobs = true;

	public string deathMessage = "{0} has been killed.";

	public bool battleWound;

	public InjuryDef injury;

	public InjuryDef nonlocalInjury;

	public InjuryDef skinInjury;

	public InjuryDef solidInjury;
}
