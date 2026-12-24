using System.Linq;
using Verse;

namespace RimWorld;

public static class PawnApparelGenerator
{
	public static void GenerateStartingApparelFor(Pawn pawn)
	{
		if (pawn.apparel == null || pawn.kindDef.outfits == null || pawn.kindDef.outfits.Count == 0)
		{
			return;
		}
		PawnOutfitDef def2 = pawn.kindDef.outfits.RandomElementByWeight((OutfitRecord ou) => ou.commonality).def;
		string tag;
		foreach (string apparelTag in def2.apparelTags)
		{
			tag = apparelTag;
			ThingDef def3 = DefDatabase<ThingDef>.AllDefs.Where((ThingDef def) => def.apparel != null && def.apparel.tags.Contains(tag)).RandomElement();
			Apparel apparel = (Apparel)ThingMaker.MakeThing(def3);
			pawn.apparel.SetApparel(apparel);
		}
	}
}
