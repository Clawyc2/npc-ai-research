using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Building_OrbitalTradeBeacon : Building
{
	private const float TradeRadius = 7.9f;

	public IEnumerable<IntVec3> TradeableCells => GenRadial.RadialCellsAround(base.Position, 7.9f, useCenter: true);

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		if (Mathf.Abs(def.specialDisplayRadius - 7.9f) > 0.01f)
		{
			Log.Error("Orbital trade beacon's specialDisplayRadius should match its TradeRadius of " + 7.9f);
		}
	}
}
