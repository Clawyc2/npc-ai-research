using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VerseBase;

namespace Verse;

public class EntityDef : Def
{
	public EntityType eType;

	public EntityCategory category;

	public IntVec2 size = new IntVec2(1, 1);

	public float flammability;

	public bool menuHidden;

	public string texturePath;

	[LoadAlias("uiIconPath")]
	public string uiIconPath;

	public string textureFolderPath;

	public AltitudeLayer altitudeLayer = AltitudeLayer.Item;

	public Color drawColor = Color.white;

	public bool overdraw;

	public MatBaseType baseMaterialType;

	[Unsaved]
	public Material baseMaterial = MatBases.Cutout;

	[Unsaved]
	public Material drawMat = BaseContent.BadMat;

	[Unsaved]
	public Texture2D uiIcon = BaseContent.BadTex;

	[Unsaved]
	public List<Material> folderDrawMats;

	[Unsaved]
	public ThingDef blueprintDef;

	[Unsaved]
	public ThingDef frameDef;

	public int pathCost;

	public float fertility = -1f;

	public float workToBuild = 1f;

	public List<ThingAmount> costList = new List<ThingAmount>();

	public BeautyCategory beauty = BeautyCategory.Neutral;

	public TerrainAffordance surfaceNeeded;

	public List<ThingDef> buildingPrerequisites = new List<ThingDef>();

	public ResearchProjectDef researchPrerequisite;

	public int placingDraggableDimensions;

	public EffecterDef constructionEffect;

	public EffecterDef repairEffect;

	public ConstructionAnimation constructionAnimation;

	public Traversability passability;

	public bool rotatable = true;

	public IntVec3 interactionSquareOffset = new IntVec3(0, 0, 0);

	public bool hasInteractionSquare;

	public List<ThingAmount> filthLeavings = new List<ThingAmount>();

	public float specialDisplayRadius;

	public List<Type> placementRestricters;

	public string designationCategory;

	public KeyCode designationHotKey;

	[Unsaved]
	private List<PlacementRestricter> placementRestrictersInstantiatedInt;

	public float altitude => Altitudes.AltitudeFor(altitudeLayer);

	public bool Flammable => flammability > 0.001f;

	public List<PlacementRestricter> PlacementRestrictersInstantiated
	{
		get
		{
			if (placementRestricters == null)
			{
				return null;
			}
			placementRestrictersInstantiatedInt = new List<PlacementRestricter>();
			foreach (Type placementRestricter in placementRestricters)
			{
				placementRestrictersInstantiatedInt.Add((PlacementRestricter)Activator.CreateInstance(placementRestricter));
			}
			return placementRestrictersInstantiatedInt;
		}
	}

	public override void PostLoad()
	{
		base.PostLoad();
		if (baseMaterialType != 0)
		{
			baseMaterial = MatBases.MatOfType(baseMaterialType);
		}
		if (!textureFolderPath.NullOrEmpty())
		{
			folderDrawMats = MaterialPool.MatsFromFolder(textureFolderPath, baseMaterial).ToList();
			drawMat = folderDrawMats[0];
		}
		else if (!texturePath.NullOrEmpty())
		{
			Texture2D tex = ContentFinder<Texture2D>.Get(texturePath);
			MaterialRequest req = new MaterialRequest(tex, baseMaterial, drawColor);
			drawMat = MaterialPool.MatFrom(req);
		}
		if (!uiIconPath.NullOrEmpty())
		{
			uiIcon = ContentFinder<Texture2D>.Get(uiIconPath);
		}
		else if (drawMat != null && drawMat != BaseContent.BadMat)
		{
			uiIcon = (Texture2D)drawMat.mainTexture;
		}
		else if (folderDrawMats != null)
		{
			uiIcon = (Texture2D)folderDrawMats[0].mainTexture;
		}
	}

	public override void ResolveReferences()
	{
		base.ResolveReferences();
	}

	public override IEnumerable<string> ConfigErrors()
	{
		foreach (string item in base.ConfigErrors())
		{
			yield return item;
		}
		if (folderDrawMats != null && folderDrawMats.Count == 0)
		{
			yield return defName + " has textureFolderPath with no textures in it.";
		}
	}

	public override string ToString()
	{
		return defName;
	}

	public override int GetHashCode()
	{
		return defName.GetHashCode();
	}
}
