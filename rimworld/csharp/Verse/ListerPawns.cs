using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse.AI;

namespace Verse;

public class ListerPawns
{
	private bool initialized;

	private HashSet<Pawn> allPawns = new HashSet<Pawn>();

	private Dictionary<Faction, List<Pawn>> pawnsInFaction = new Dictionary<Faction, List<Pawn>>();

	private Dictionary<Faction, List<Pawn>> pawnsHostileToFaction = new Dictionary<Faction, List<Pawn>>();

	private HashSet<Pawn> prisonersOfColony = new HashSet<Pawn>();

	private HashSet<Pawn> psychoticPawns = new HashSet<Pawn>();

	public IEnumerable<Pawn> AllPawns => allPawns;

	public IEnumerable<Pawn> FreeColonists => from p in PawnsInFaction(Faction.OfColony)
		where p.JailerFaction == null
		select p;

	public IEnumerable<Pawn> PrisonersOfColony => prisonersOfColony;

	public IEnumerable<Pawn> ColonistsAndPrisoners => FreeColonists.Concat(prisonersOfColony);

	public IEnumerable<Pawn> PawnsHostileToColony => PawnsHostileTo(Faction.OfColony);

	public int ColonistCount => pawnsInFaction[Faction.OfColony].Count;

	public int FreeColonistsCount => FreeColonists.Count();

	public int PrisonersOfColonyCount => prisonersOfColony.Count;

	private void RegisterAllFactions()
	{
		pawnsInFaction.Clear();
		pawnsHostileToFaction.Clear();
		foreach (Faction allFaction in Find.FactionManager.AllFactions)
		{
			pawnsInFaction.Add(allFaction, new List<Pawn>());
			pawnsHostileToFaction.Add(allFaction, new List<Pawn>());
		}
		initialized = true;
	}

	public IEnumerable<Pawn> PawnsHostileTo(Faction faction)
	{
		if (!initialized)
		{
			RegisterAllFactions();
		}
		foreach (Pawn psychoticPawn in psychoticPawns)
		{
			yield return psychoticPawn;
		}
		if (faction == null)
		{
			Log.Error("Called PawnsHostileTo with null faction.");
			yield break;
		}
		foreach (Pawn item in pawnsHostileToFaction[faction])
		{
			yield return item;
		}
	}

	public IEnumerable<Pawn> PawnsInFaction(Faction faction)
	{
		if (!initialized)
		{
			RegisterAllFactions();
		}
		if (faction == null)
		{
			Log.Error("Called PawnsInFaction with null faction.");
			yield break;
		}
		foreach (Pawn item in pawnsInFaction[faction])
		{
			yield return item;
		}
	}

	public void RegisterPawn(Pawn p)
	{
		if (!initialized)
		{
			RegisterAllFactions();
		}
		if (!allPawns.Contains(p))
		{
			allPawns.Add(p);
		}
		if (p.Faction != null)
		{
			if (!pawnsInFaction[p.Faction].Contains(p))
			{
				pawnsInFaction[p.Faction].Add(p);
				if (p.Faction == Faction.OfColony)
				{
					Find.Storyteller.intenderPopulation.Notify_PopulationGained();
				}
			}
			foreach (Faction allFaction in Find.FactionManager.AllFactions)
			{
				if (p.HostileTo(allFaction) && !pawnsHostileToFaction[allFaction].Contains(p))
				{
					pawnsHostileToFaction[allFaction].Add(p);
				}
			}
		}
		if (p.JailerFaction == Faction.OfColony && !prisonersOfColony.Contains(p))
		{
			prisonersOfColony.Add(p);
		}
	}

	public void DeRegisterPawn(Pawn p)
	{
		if (allPawns.Contains(p))
		{
			allPawns.Remove(p);
		}
		foreach (Faction allFaction in Find.FactionManager.AllFactions)
		{
			if (pawnsInFaction[allFaction].Contains(p))
			{
				pawnsInFaction[allFaction].Remove(p);
			}
			if (pawnsHostileToFaction[allFaction].Contains(p))
			{
				pawnsHostileToFaction[allFaction].Remove(p);
			}
		}
		if (prisonersOfColony.Contains(p))
		{
			prisonersOfColony.Remove(p);
		}
	}

	public void UpdateRegistryForPawn(Pawn p)
	{
		DeRegisterPawn(p);
		RegisterPawn(p);
	}

	public void Notify_SanityStateChanged(Pawn pawn, SanityState sanityState)
	{
		if (sanityState == SanityState.Psychotic && !psychoticPawns.Contains(pawn))
		{
			psychoticPawns.Add(pawn);
		}
		if (sanityState != SanityState.Psychotic && psychoticPawns.Contains(pawn))
		{
			psychoticPawns.Remove(pawn);
		}
	}
}
