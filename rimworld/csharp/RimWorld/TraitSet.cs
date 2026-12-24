using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class TraitSet : Saveable
{
	protected Pawn pawn;

	public List<Trait> allTraits = new List<Trait>();

	public TraitSet(Pawn pawn)
	{
		this.pawn = pawn;
	}

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref allTraits, "allTraits", LookMode.Deep);
	}

	public void GainTrait(Trait trait)
	{
		if (HasTrait(trait.def))
		{
			Log.Warning(string.Concat(pawn, " already has trait ", trait.def));
		}
		else
		{
			allTraits.Add(trait);
		}
	}

	public bool HasTrait(TraitDef tDef)
	{
		for (int i = 0; i < allTraits.Count; i++)
		{
			if (allTraits[i].def == tDef)
			{
				return true;
			}
		}
		return false;
	}

	public float TotalTraitsEffectOnStat(PawnStatDef stat)
	{
		float num = 0f;
		for (int i = 0; i < allTraits.Count; i++)
		{
			num += allTraits[i].EffectOnStat(stat);
		}
		return num;
	}
}
