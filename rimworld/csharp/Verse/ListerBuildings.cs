using System.Collections.Generic;
using System.Linq;
using RimWorld;

namespace Verse;

public class ListerBuildings
{
	public List<Building> allBuildingsColonist = new List<Building>();

	public HashSet<Building> allBuildingsColonistCombatTargets = new HashSet<Building>();

	public HashSet<Building> allBuildingsColonistElecFire = new HashSet<Building>();

	public void Add(Building b)
	{
		if (b.def.building != null && b.def.building.naturalBuilding)
		{
			return;
		}
		if (b.Faction == Faction.OfColony)
		{
			allBuildingsColonist.Add(b);
			if (b.def.combatTargetBuilding)
			{
				allBuildingsColonistCombatTargets.Add(b);
			}
		}
		CompProperties compProperties = b.def.CompDefForAssignableFrom<CompPower>();
		if (compProperties != null && compProperties.startElectricalFires)
		{
			allBuildingsColonistElecFire.Add(b);
		}
	}

	public void Remove(Building b)
	{
		if (b.Faction == Faction.OfColony)
		{
			allBuildingsColonist.Remove(b);
			if (b.def.combatTargetBuilding)
			{
				allBuildingsColonistCombatTargets.Remove(b);
			}
		}
		CompProperties compProperties = b.def.CompDefForAssignableFrom<CompPower>();
		if (compProperties != null && compProperties.startElectricalFires)
		{
			allBuildingsColonistElecFire.Remove(b);
		}
	}

	public bool ColonistsHaveBuilding(EntityType eType)
	{
		return allBuildingsColonist.Any((Building b) => b.def.eType == eType);
	}

	public bool ColonistsHaveBuilding(ThingDef def)
	{
		return allBuildingsColonist.Any((Building b) => b.def == def);
	}

	public IEnumerable<Building> AllBuildingsColonistOfType(EntityType eType)
	{
		foreach (Building b in allBuildingsColonist)
		{
			if (b.def.eType == eType)
			{
				yield return b;
			}
		}
	}

	public IEnumerable<T> AllBuildingsColonistOfClass<T>() where T : Building
	{
		foreach (Building b in allBuildingsColonist)
		{
			if (b is T casted)
			{
				yield return casted;
			}
		}
	}
}
