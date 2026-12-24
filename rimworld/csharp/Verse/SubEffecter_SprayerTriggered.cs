namespace Verse;

public class SubEffecter_SprayerTriggered : SubEffecter_Sprayer
{
	public SubEffecter_SprayerTriggered(SubEffecterDef def)
		: base(def)
	{
	}

	public override void SubTrigger(Thing A, Thing B)
	{
		MakeMote(A, B);
	}
}
