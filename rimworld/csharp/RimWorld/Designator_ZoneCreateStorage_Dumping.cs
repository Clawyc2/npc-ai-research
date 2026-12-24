using UnityEngine;
using Verse;

namespace RimWorld;

public class Designator_ZoneCreateStorage_Dumping : Designator_ZoneCreateStorage
{
	public Designator_ZoneCreateStorage_Dumping()
	{
		preset = StorageSettingsPreset.DumpingStockpile;
		defaultLabel = preset.PresetName();
		defaultDesc = "DesignatorZoneCreateStorageDumpingDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/ZoneCreate");
		hotKey = KeyBinds.designatorZoneDumping;
	}

	public override void FinalizeDesignationSucceeded()
	{
		base.FinalizeDesignationSucceeded();
		Find.ConceptTracker.TeachOpportunity(ConceptDefOf.StorageTab, OpportunityType.GoodToKnow);
	}
}
