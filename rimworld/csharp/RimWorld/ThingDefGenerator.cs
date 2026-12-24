using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class ThingDefGenerator
{
	public static void GenerateImpliedThingDefs()
	{
		IEnumerable<ThingDef> enumerable = ConstructionUtility.ImpliedBlueprintAndFrameDefs().Concat(MoteDefMaker.ImpliedMoteDefsFromTextures()).Concat(SeedDefMaker.ImpliedSeedDefs())
			.Concat(MeatDefMaker.ImpliedMeatDefs())
			.Concat(CorpseDefMaker.ImpliedCorpseDefs());
		foreach (ThingDef item in enumerable)
		{
			item.PostLoad();
			DefDatabase<ThingDef>.Add(item);
		}
	}
}
