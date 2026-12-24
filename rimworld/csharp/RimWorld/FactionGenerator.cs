using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class FactionGenerator
{
	private const int MinStartVisibleFactions = 5;

	public static IEnumerable<Faction> GeneratedInitialFactions()
	{
		Faction colonyFaction = NewGeneratedFaction(FactionDef.Named("Colony"));
		colonyFaction.name = "Colony".Translate();
		yield return colonyFaction;
		int numVisibleMade = 0;
		foreach (FactionDef facDef in DefDatabase<FactionDef>.AllDefs)
		{
			for (int i = 0; i < facDef.requiredCountAtGameStart; i++)
			{
				yield return NewGeneratedFaction(facDef);
				if (!facDef.hidden)
				{
					numVisibleMade++;
				}
			}
		}
		for (; numVisibleMade < 5; numVisibleMade++)
		{
			yield return NewGeneratedFaction(DefDatabase<FactionDef>.AllDefs.Where((FactionDef fa) => fa.canMakeRandomly).RandomElement());
		}
	}

	public static Faction NewGeneratedFaction()
	{
		return NewGeneratedFaction(DefDatabase<FactionDef>.GetRandom());
	}

	public static Faction NewGeneratedFaction(FactionDef facDef)
	{
		Faction faction = new Faction();
		faction.def = facDef;
		if (facDef.fixedName != null)
		{
			faction.name = facDef.fixedName;
		}
		else
		{
			faction.name = facDef.factionNameMaker.GetRandomName(Find.FactionManager.AllFactionsVisible.Select((Faction fac) => fac.name));
		}
		foreach (Faction allFaction in Find.FactionManager.AllFactions)
		{
			faction.TryMakeInitialRelationsWith(allFaction);
		}
		return faction;
	}
}
