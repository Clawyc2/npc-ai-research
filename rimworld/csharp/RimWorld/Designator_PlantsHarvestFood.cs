using UnityEngine;
using Verse;

namespace RimWorld;

public class Designator_PlantsHarvestFood : Designator_Plants
{
	public Designator_PlantsHarvestFood()
	{
		defaultLabel = "DesignatorHarvestFood".Translate();
		defaultDesc = "DesignatorHarvestFoodDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/HarvestFood");
		dragSound = SoundDefOf.Drag_Standard;
		useMouseIcon = true;
		designateSucceededSound = SoundDef.Named("DesignateHarvestSucceeded");
		designateFailedSound = SoundDef.Named("DesignateHarvestFailed");
		hotKey = KeyBinds.designatorHarvestPlants;
	}

	public override AcceptanceReport CanDesignateAt(IntVec3 sq)
	{
		if (!sq.InBounds())
		{
			return false;
		}
		if (sq.Fogged())
		{
			return false;
		}
		Plant plant = sq.GetPlant();
		if (plant == null)
		{
			return false;
		}
		if (!plant.HarvestableNow)
		{
			return false;
		}
		if (plant.def.plant.harvestTag != "Food")
		{
			return false;
		}
		if (Find.DesignationManager.DesignationOn(plant, DesignationDefOf.HarvestPlant) != null)
		{
			return false;
		}
		return true;
	}

	public override void DesignateAtSingle(IntVec3 sq)
	{
		Find.DesignationManager.AddDesignation(new Designation(sq.GetPlant(), DesignationDefOf.HarvestPlant));
	}

	public override void FinalizeDesignationFailed()
	{
		Messages.Message("MessageMustDesignateHarvestableFood".Translate(), MessageSound.Reject);
	}
}
