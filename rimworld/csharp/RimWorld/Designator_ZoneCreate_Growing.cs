using UnityEngine;
using Verse;

namespace RimWorld;

public class Designator_ZoneCreate_Growing : Designator_ZoneCreate
{
	protected override string NewZoneLabel => "GrowingZone".Translate();

	public Designator_ZoneCreate_Growing()
	{
		zoneTypeToPlace = typeof(Zone_Growing);
		defaultLabel = "GrowingZone".Translate();
		defaultDesc = "DesignatorGrowingZoneDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/ZoneCreate");
		hotKey = KeyBinds.designatorZoneGrowing;
		tutorHighlightTag = "DesignatorZoneCreateGrowing";
	}

	public override AcceptanceReport CanDesignateAt(IntVec3 c)
	{
		if (!base.CanDesignateAt(c).accepted)
		{
			return false;
		}
		if (Find.FertilityGrid.FertilityAt(c) < ThingDefOf.PlantPotato.plant.fertilityMin)
		{
			return false;
		}
		return true;
	}

	protected override Zone MakeNewZone()
	{
		KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.GrowingFood, KnowledgeAmount.Total);
		return new Zone_Growing();
	}
}
