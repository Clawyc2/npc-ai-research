using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_PlantHarvest : JobDriver_PlantWork
{
	public JobDriver_PlantHarvest(Pawn pawn)
		: base(pawn)
	{
		xpGain = 50f;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		foreach (Toil item in base.MakeNewToils())
		{
			yield return item;
		}
		yield return Toils_General.RemoveDesignationsOnThing(TargetIndex.A, DesignationDefOf.HarvestPlant);
	}
}
