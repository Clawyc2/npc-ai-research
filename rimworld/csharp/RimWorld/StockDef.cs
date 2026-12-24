using UnityEngine;
using Verse;

namespace RimWorld;

public class StockDef
{
	public ThingDef itemDef;

	public PriceType dropPriceModifier;

	public PriceType launchPriceModifier;

	public int amountMin;

	public int amountMax;

	public void PostLoad()
	{
		if (launchPriceModifier == PriceType.Undefined && dropPriceModifier > PriceType.VeryCheap)
		{
			launchPriceModifier = dropPriceModifier - 1;
		}
	}

	public void ResolveReferences()
	{
	}

	public int RandomAmount()
	{
		return Mathf.CeilToInt(Rand.RangeInclusive(amountMin, amountMax));
	}
}
