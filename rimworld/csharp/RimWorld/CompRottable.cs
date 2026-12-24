using Verse;

namespace RimWorld;

public class CompRottable : ThingComp
{
	public int age;

	private CompProperties_Rottable DefRot => (CompProperties_Rottable)def;

	public RotStage Stage
	{
		get
		{
			if (age < DefRot.ticksToRotStart)
			{
				return RotStage.Fresh;
			}
			if (age < DefRot.ticksToDessicated)
			{
				return RotStage.Rotting;
			}
			return RotStage.Dessicated;
		}
	}

	public override void CompTickRare()
	{
		age += 250;
		if (Stage == RotStage.Rotting && DefRot.rotDamagePerDay > 0 && age % 20000 == 0)
		{
			DamageInfo dinfo = new DamageInfo(DamageTypeDefOf.Rotting, DefRot.rotDamagePerDay, null);
			parent.TakeDamage(dinfo);
		}
	}

	public override void CompExposeData()
	{
		base.CompExposeData();
		Scribe_Values.LookValue(ref age, "age", 0);
	}

	public override string CompInspectString()
	{
		return Stage switch
		{
			RotStage.Fresh => "RotStateFresh".Translate(), 
			RotStage.Rotting => "RotStateRotting".Translate(), 
			RotStage.Dessicated => "RotStateDessicated".Translate(), 
			_ => "Rot error", 
		};
	}
}
