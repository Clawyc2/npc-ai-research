using UnityEngine;
using Verse;

namespace RimWorld;

public class Designator_PlantsCut : Designator_Plants
{
	public Designator_PlantsCut()
	{
		defaultLabel = "DesignatorCutPlants".Translate();
		defaultDesc = "DesignatorCutPlantsDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/CutPlants");
		dragSound = SoundDefOf.Drag_Standard;
		useMouseIcon = true;
		designateSucceededSound = SoundDef.Named("DesignateCutPlantsSucceeded");
		designateFailedSound = SoundDef.Named("DesignateCutPlantsFailed");
		hotKey = KeyBinds.designatorCutPlants;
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
		if (Find.DesignationManager.DesignationOn(plant, DesignationDefOf.CutPlant) != null)
		{
			return false;
		}
		return true;
	}

	public override void DesignateAtSingle(IntVec3 sq)
	{
		Find.DesignationManager.AddDesignation(new Designation(sq.GetPlant(), DesignationDefOf.CutPlant));
	}

	public override void FinalizeDesignationFailed()
	{
		Messages.Message("MessageMustDesignatePlants".Translate(), MessageSound.Reject);
	}
}
