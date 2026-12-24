using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public class SpawnGroup
{
	public int selectionWeight;

	public List<PawnKindDef> kinds = new List<PawnKindDef>();

	private float overrideCost = -1f;

	[Unsaved]
	private float calculatedCost = -1f;

	public float Cost
	{
		get
		{
			if (overrideCost > 0f)
			{
				return overrideCost;
			}
			if (calculatedCost < 0f)
			{
				calculatedCost = kinds.Sum((PawnKindDef k) => k.pointsCost);
			}
			return calculatedCost;
		}
	}
}
