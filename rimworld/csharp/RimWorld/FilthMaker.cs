using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class FilthMaker
{
	public static void MakeFilth(IntVec3 sq, ThingDef filthDef, int count)
	{
		for (int i = 0; i < count; i++)
		{
			MakeFilth(sq, filthDef, null, shouldPropagate: true);
		}
	}

	public static bool MakeFilth(IntVec3 sq, ThingDef filthDef, string source)
	{
		return MakeFilth(sq, filthDef, Gen.YieldSingle(source), shouldPropagate: true);
	}

	public static void MakeFilth(IntVec3 sq, ThingDef filthDef, IEnumerable<string> sources)
	{
		MakeFilth(sq, filthDef, sources, shouldPropagate: true);
	}

	private static bool MakeFilth(IntVec3 sq, ThingDef filthDef, IEnumerable<string> sources, bool shouldPropagate)
	{
		Filth filth = (Filth)(from t in Find.ThingGrid.ThingsAt(sq)
			where t.def == filthDef
			select t).FirstOrDefault();
		if (!sq.Walkable() || (filth != null && !filth.CanBeThickened))
		{
			if (shouldPropagate)
			{
				foreach (IntVec3 item in GenAdj.AdjacentSquares8WayRandomized)
				{
					IntVec3 sq2 = sq + item;
					if (MakeFilth(sq2, filthDef, sources, shouldPropagate: false))
					{
						return true;
					}
				}
			}
			filth?.AddSources(sources);
			return false;
		}
		if (filth != null)
		{
			filth.ThickenFilth();
			filth.AddSources(sources);
		}
		else
		{
			Filth filth2 = (Filth)ThingMaker.MakeThing(filthDef);
			filth2.AddSources(sources);
			GenSpawn.Spawn(filth2, sq);
		}
		return true;
	}
}
