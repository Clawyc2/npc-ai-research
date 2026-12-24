namespace Verse;

public class InjuryDef : Def
{
	public float painPerDamage = 1f;

	public string oldLabel = "Error";

	public float oldPainPerDamage = 0.5f;

	public bool nonlocal;

	public bool naturallyHealed;

	public float bleeding = 1f;

	public float becomeOldChance = 1f;

	public bool combine;

	public string destroyedLabel = "Error";

	public string destroyedOutLabel = string.Empty;

	public string treatedWellLabel = "Error";

	public string treatedLabel = "Error";

	public string innerTreatedWellLabel = "Error";

	public string innerTreatedLabel = "Error";

	public string solidTreatedWellLabel = "Error";

	public string solidTreatedLabel = "Error";
}
