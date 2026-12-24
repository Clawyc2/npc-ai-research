namespace Verse;

public class SubEffecter_SprayerChance : SubEffecter_Sprayer
{
	public SubEffecter_SprayerChance(SubEffecterDef def)
		: base(def)
	{
	}

	public override void SubEffectTick(Thing A, Thing B)
	{
		float num = def.chancePerTick;
		if (def.spawnLocType == MoteSpawnLocType.RandomSquareOnTarget)
		{
			num *= (float)(B.def.size.x * B.def.size.z);
		}
		if (Rand.Value < num)
		{
			MakeMote(A, B);
		}
	}
}
