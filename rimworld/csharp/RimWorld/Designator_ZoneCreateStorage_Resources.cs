using UnityEngine;
using Verse;

namespace RimWorld;

public class Designator_ZoneCreateStorage_Resources : Designator_ZoneCreateStorage
{
	public Designator_ZoneCreateStorage_Resources()
	{
		preset = StorageSettingsPreset.DefaultStockpile;
		defaultLabel = preset.PresetName();
		defaultDesc = "DesignatorZoneCreateStorageResourcesDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/ZoneCreate");
		hotKey = KeyBinds.designatorZoneResources;
	}

	public override void FinalizeDesignationSucceeded()
	{
		base.FinalizeDesignationSucceeded();
		Find.ConceptTracker.TeachOpportunity(ConceptDefOf.StorageTab, OpportunityType.GoodToKnow);
	}
}
