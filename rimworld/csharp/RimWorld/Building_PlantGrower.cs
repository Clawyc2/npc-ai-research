using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public class Building_PlantGrower : Building, PlantToGrowSettable
{
	private ThingDef plantDefToGrow;

	private CompPowerTrader compPower;

	public IEnumerable<Plant> PlantsOnMe
	{
		get
		{
			foreach (IntVec3 sq in GenAdj.CellsOccupiedBy(this))
			{
				foreach (Thing t in Find.ThingGrid.ThingsAt(sq))
				{
					if (t.def.category == EntityCategory.Plant)
					{
						yield return (Plant)t;
					}
				}
			}
		}
	}

	public override void PostMake()
	{
		base.PostMake();
		plantDefToGrow = def.building.defaultPlantToGrow;
	}

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		compPower = GetComp<CompPowerTrader>();
		KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.GrowingFood, KnowledgeAmount.Total);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Defs.LookDef(ref plantDefToGrow, "plantDefToGrow");
	}

	public override void TickRare()
	{
		if (compPower == null || compPower.PowerOn)
		{
			return;
		}
		foreach (Plant item in PlantsOnMe)
		{
			DamageInfo dinfo = new DamageInfo(DamageTypeDefOf.Rotting, 4, null);
			item.TakeDamage(dinfo);
		}
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		base.Destroy(mode);
		if (!def.building.plantsDestroyWithMe)
		{
			return;
		}
		foreach (Plant item in PlantsOnMe.ToList())
		{
			item.Destroy();
		}
	}

	public ThingDef GetPlantDefToGrow()
	{
		return plantDefToGrow;
	}

	public void SetPlantDefToGrow(ThingDef plantDef)
	{
		plantDefToGrow = plantDef;
	}

	public bool ShouldSowNow()
	{
		return compPower == null || compPower.PowerOn;
	}
}
