using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Blueprint : Thing, Constructible
{
	protected readonly Color DrawColor = new Color(0.5f, 0.8f, 1f, 0.35f);

	public override string Label => def.entityDefToBuild.label + "BlueprintLabelExtra".Translate();

	public IEnumerable<ThingAmount> NeededResources()
	{
		foreach (ThingAmount cost in def.entityDefToBuild.costList)
		{
			yield return cost;
		}
	}

	public override void Tick()
	{
		base.Tick();
		if (!ConstructionUtility.CanBuildOnTerrain(def.entityDefToBuild, base.Position, rotation))
		{
			CancelBlueprint();
		}
	}

	public void CancelBlueprint()
	{
		Destroy();
	}

	public override IEnumerable<Command> GetCommands()
	{
		if (base.Faction == Faction.OfColony)
		{
			yield return new Command_Action
			{
				icon = ContentFinder<Texture2D>.Get("UI/Designators/Cancel"),
				defaultDesc = "CommandCancelConstructionDesc".Translate(),
				hotKey = KeyCode.X,
				action = CancelBlueprint,
				defaultLabel = "CommandCancelConstructionLabel".Translate(),
				groupKey = 71111
			};
		}
	}

	public Thing BlockingThing()
	{
		return FirstBlockingThing(haulableOnly: false, null);
	}

	public Thing BlockingThingExcept(Thing thingToIgnore)
	{
		return FirstBlockingThing(haulableOnly: false, thingToIgnore);
	}

	public Thing BlockingHaulable()
	{
		return FirstBlockingThing(haulableOnly: true, null);
	}

	private Thing FirstBlockingThing(bool haulableOnly, Thing thingToIgnore)
	{
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(this))
		{
			foreach (Thing item2 in item)
			{
				if (!BlocksPlacement(item2) || (haulableOnly && !item2.def.EverHaulable) || item2 == thingToIgnore)
				{
					continue;
				}
				return item2;
			}
		}
		return null;
	}

	private bool BlocksPlacement(Thing t)
	{
		if (def.entityDefToBuild is TerrainDef)
		{
			return false;
		}
		if (def.entityDefToBuild.eType == EntityType.Building_PowerPlantGeothermal && t.def.eType == EntityType.SteamGeyser)
		{
			return false;
		}
		if (t.def.category == EntityCategory.Plant)
		{
			return false;
		}
		ThingDef thingDef = def.entityDefToBuild as ThingDef;
		if (thingDef != null)
		{
			if (thingDef.EverTransmitsPower && t.def.eType == EntityType.Building_PowerConduit && thingDef.eType != EntityType.Building_PowerConduit)
			{
				return false;
			}
			if (thingDef.eType == EntityType.Door && t.def.eType == EntityType.Wall)
			{
				return false;
			}
		}
		if (t.def.category == EntityCategory.Building)
		{
			return true;
		}
		if (t.def.category == EntityCategory.Pawn)
		{
			return def.entityDefToBuild.passability == Traversability.Impassable;
		}
		if (t.def.category == EntityCategory.Item && def.entityDefToBuild.passability == Traversability.Impassable)
		{
			return true;
		}
		if (t.def.Fillage >= FillCategory.Partial && thingDef != null && thingDef.Fillage >= FillCategory.Partial)
		{
			return true;
		}
		return false;
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetInspectString());
		stringBuilder.Append("ContainedResources".Translate());
		stringBuilder.Append(":\n");
		foreach (ThingAmount item in NeededResources())
		{
			stringBuilder.Append(item.thingDef.label);
			stringBuilder.Append(": 0 of ");
			stringBuilder.Append(item.count);
			stringBuilder.Append("\n");
		}
		stringBuilder.Append("WorkLeft".Translate());
		stringBuilder.Append(": ");
		stringBuilder.Append(def.entityDefToBuild.workToBuild.ToString("######0"));
		return stringBuilder.ToString();
	}
}
