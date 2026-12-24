using System.Collections.Generic;
using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld;

public class BuildingProperties
{
	public List<string> buildingTags = new List<string>();

	public bool naturalBuilding;

	public bool wantsHopperAdjacent;

	public ConceptDef spawnedConceptLearnOpportunity;

	public bool ignoreNeedsPower;

	public SoundDef soundAmbient;

	public bool shipPart;

	public bool canPlaceOverImpassablePlant = true;

	public float bed_RestEffectiveness;

	public int bed_HealTickInterval = 5000;

	public bool bed_ShowSleeperBody;

	public string bed_graphicPath_forPrisoner;

	public string bed_graphicPath_medical;

	public string bed_graphicPath_medicalForPrisoner;

	[Unsaved]
	public Graphic bed_graphic_forPrisoner;

	[Unsaved]
	public Graphic bed_graphic_medical;

	[Unsaved]
	public Graphic bed_graphic_medicalForPrisoner;

	public int foodCostPerDispense;

	public SoundDef soundDispense;

	public ThingDef turretGunDef;

	public int turretBurstWarmupTicks;

	public int turretBurstCooldownTicks = -1;

	public string turretTopTexturePath;

	[Unsaved]
	public Material turretTopMat;

	public SoundDef soundDoorOpenPowered = SoundDef.Named("DoorOpen");

	public SoundDef soundDoorClosePowered = SoundDef.Named("DoorClose");

	public SoundDef soundDoorOpenManual = SoundDef.Named("DoorOpenManual");

	public SoundDef soundDoorCloseManual = SoundDef.Named("DoorCloseManual");

	public ThingDef defaultPlantToGrow;

	public bool supportsPlants;

	public bool plantsDestroyWithMe;

	public SoundDef mineableSoundMined;

	public ThingDef mineableThing;

	public int mineableYield;

	public float mineableNonMinedEfficiency;

	public float mineableDropChance = 1f;

	public StorageSettings fixedStorageSettings;

	public StorageSettings defaultStorageSettings;

	private static readonly Color PrisonerBedColor = new Color(1f, 61f / 85f, 11f / 85f);

	public IEnumerable<string> ErrorCheck(ThingDef parentDef)
	{
		if (parentDef.eType != EntityType.Bed && (!bed_graphicPath_forPrisoner.NullOrEmpty() || !bed_graphicPath_medical.NullOrEmpty() || !bed_graphicPath_medicalForPrisoner.NullOrEmpty()))
		{
			yield return parentDef.defName + " does not have Bed eType but has bed graphics assigned.";
		}
	}

	public void PostLoadSpecial(ThingDef parentDef)
	{
		if (parentDef.eType == EntityType.Bed)
		{
			if (!bed_graphicPath_forPrisoner.NullOrEmpty())
			{
				bed_graphic_forPrisoner = GraphicDatabase<Graphic>.GetGraphic(bed_graphicPath_forPrisoner, parentDef.drawColor, parentDef.baseMaterial);
			}
			else
			{
				bed_graphic_forPrisoner = GraphicDatabase<Graphic>.GetGraphic(parentDef.graphicPath, PrisonerBedColor, parentDef.baseMaterial);
			}
			if (!bed_graphicPath_medical.NullOrEmpty())
			{
				bed_graphic_medical = GraphicDatabase<Graphic>.GetGraphic(bed_graphicPath_medical, parentDef.drawColor, parentDef.baseMaterial);
			}
			else
			{
				bed_graphic_medical = GraphicDatabase<Graphic>.GetGraphic(parentDef.graphicPath, Color.white, parentDef.baseMaterial);
			}
			if (!bed_graphicPath_medicalForPrisoner.NullOrEmpty())
			{
				bed_graphic_medicalForPrisoner = GraphicDatabase<Graphic>.GetGraphic(bed_graphicPath_medicalForPrisoner, parentDef.drawColor, parentDef.baseMaterial);
			}
			else
			{
				bed_graphic_medicalForPrisoner = GraphicDatabase<Graphic>.GetGraphic(parentDef.graphicPath, PrisonerBedColor, parentDef.baseMaterial);
			}
		}
	}

	public void ResolveReferencesSpecial()
	{
		turretTopMat = MaterialPool.MatFrom(turretTopTexturePath);
		if (fixedStorageSettings != null)
		{
			fixedStorageSettings.allowances.ResolveReferences();
		}
		if (defaultStorageSettings == null && fixedStorageSettings != null)
		{
			defaultStorageSettings = new StorageSettings();
			defaultStorageSettings.CopyFrom(fixedStorageSettings);
		}
		if (defaultStorageSettings != null)
		{
			defaultStorageSettings.allowances.ResolveReferences();
		}
	}
}
