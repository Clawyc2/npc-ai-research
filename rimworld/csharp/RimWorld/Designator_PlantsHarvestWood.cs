using UnityEngine;
using Verse;

namespace RimWorld;

public class Designator_PlantsHarvestWood : Designator_Plants
{
	public Designator_PlantsHarvestWood()
	{
		defaultLabel = "DesignatorHarvestWood".Translate();
		defaultDesc = "DesignatorHarvestWoodDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/HarvestWood");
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
		if (plant.def.plant.harvestTag != "Wood")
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
		Messages.Message("MessageMustDesignateHarvestableWood".Translate(), MessageSound.Reject);
	}
}
