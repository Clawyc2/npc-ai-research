using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public class FactionManager : Saveable
{
	private List<Faction> allFactions = new List<Faction>();

	public IEnumerable<Faction> AllFactions => allFactions;

	public IEnumerable<Faction> AllFactionsVisible => allFactions.Where((Faction fa) => !fa.def.hidden);

	public IEnumerable<Faction> AllFactionsInViewOrder => AllFactionsVisible.OrderByDescending((Faction fa) => fa.def.startingGoodwill.Average);

	public Faction ColonyFaction
	{
		get
		{
			if (allFactions.Count < 1)
			{
				return null;
			}
			return allFactions[0];
		}
	}

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref allFactions, "allFactions", LookMode.Deep);
	}

	public void Add(Faction faction)
	{
		allFactions.Add(faction);
	}

	public void FactionManagerTick()
	{
		for (int i = 0; i < allFactions.Count; i++)
		{
			allFactions[i].FactionTick();
		}
	}

	public Faction FirstFactionOfDef(FactionDef facDef)
	{
		return AllFactions.First((Faction fac) => fac.def == facDef);
	}
}
