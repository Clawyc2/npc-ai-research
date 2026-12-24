using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld;

public static class ConstructionUtility
{
	public static readonly string BlueprintDefNameSuffix = "_Blueprint";

	public static readonly string BuildingFrameDefNameSuffix = "_Frame";

	private static readonly Material TerrainBlueprintIconMat = MaterialPool.MatFrom("Things/Special/TerrainBlueprint", MatBases.MetaOverlay);

	private static ThingDef BaseBlueprintDef()
	{
		ThingDef thingDef = new ThingDef();
		thingDef.category = EntityCategory.Ethereal;
		thingDef.eType = EntityType.Blueprint;
		thingDef.label = "Unspecified blueprint";
		thingDef.thingClass = typeof(Blueprint);
		thingDef.altitudeLayer = AltitudeLayer.Blueprint;
		thingDef.useStandardHealth = false;
		thingDef.selectable = true;
		thingDef.seeThroughFog = true;
		return thingDef;
	}

	private static ThingDef BaseFrameDef()
	{
		ThingDef thingDef = new ThingDef();
		thingDef.category = EntityCategory.Building;
		thingDef.eType = EntityType.Frame;
		thingDef.label = "Unspecified building frame";
		thingDef.thingClass = typeof(Frame);
		thingDef.altitudeLayer = AltitudeLayer.Waist;
		thingDef.useStandardHealth = true;
		thingDef.selectable = true;
		thingDef.beauty = BeautyCategory.Ugly;
		return thingDef;
	}

	public static IEnumerable<ThingDef> ImpliedBlueprintAndFrameDefs()
	{
		foreach (ThingDef def in DefDatabase<ThingDef>.AllDefs.ToList())
		{
			if (def.designationCategory.NullOrEmpty())
			{
				continue;
			}
			ThingDef blueDef2 = BaseBlueprintDef();
			blueDef2.defName = def.defName + BlueprintDefNameSuffix;
			blueDef2.label = def.label + "BlueprintLabelExtra".Translate();
			blueDef2.size = def.size;
			blueDef2.thingClass = def.blueprintClass;
			blueDef2.linkFlags = def.linkFlags;
			blueDef2.linkDrawer = def.linkDrawer;
			blueDef2.overdraw = def.overdraw;
			if (def.blueprintMat != null)
			{
				blueDef2.drawMat = def.blueprintMat;
			}
			else
			{
				if (!def.texturePath.NullOrEmpty())
				{
					blueDef2.texturePath = def.texturePath;
				}
				if (!def.graphicPath.NullOrEmpty())
				{
					blueDef2.graphicPath = def.graphicPath;
				}
				blueDef2.baseMaterial = MatBases.Blueprint;
				blueDef2.drawColor = new Color(0.5f, 0.5f, 1f, 0.35f);
			}
			blueDef2.constructionEffect = null;
			if (def.eType == EntityType.Door)
			{
				blueDef2.drawerType = DrawerType.RealtimeOnly;
			}
			else
			{
				blueDef2.drawerType = DrawerType.MapMeshOnly;
			}
			blueDef2.entityDefToBuild = def;
			def.blueprintDef = blueDef2;
			yield return blueDef2;
			ThingDef frameDef2 = BaseFrameDef();
			frameDef2.defName = def.defName + BuildingFrameDefNameSuffix;
			frameDef2.label = def.label + "FrameLabelExtra".Translate();
			frameDef2.size = def.size;
			frameDef2.maxHealth = def.maxHealth;
			frameDef2.fillPercent = def.fillPercent;
			frameDef2.description = def.description;
			frameDef2.passability = def.passability;
			frameDef2.selectable = def.selectable;
			frameDef2.constructionEffect = def.constructionEffect;
			frameDef2.entityDefToBuild = def;
			def.frameDef = frameDef2;
			yield return frameDef2;
		}
		foreach (TerrainDef terrDef in DefDatabase<TerrainDef>.AllDefs)
		{
			if (!terrDef.designationCategory.NullOrEmpty())
			{
				ThingDef blueDef = BaseBlueprintDef();
				blueDef.defName = terrDef.defName + BlueprintDefNameSuffix;
				blueDef.label = terrDef.label + "BlueprintLabelExtra".Translate();
				blueDef.entityDefToBuild = terrDef;
				blueDef.drawMat = TerrainBlueprintIconMat;
				blueDef.entityDefToBuild = terrDef;
				terrDef.blueprintDef = blueDef;
				yield return blueDef;
				ThingDef frameDef = BaseFrameDef();
				frameDef.defName = terrDef.defName + BuildingFrameDefNameSuffix;
				frameDef.label = terrDef.label + "FrameLabelExtra".Translate();
				frameDef.entityDefToBuild = terrDef;
				frameDef.useStandardHealth = false;
				frameDef.fillPercent = 0f;
				frameDef.description = "Terrain building in progress.";
				frameDef.passability = Traversability.Standable;
				frameDef.selectable = true;
				frameDef.constructionEffect = terrDef.constructionEffect;
				frameDef.category = EntityCategory.Ethereal;
				frameDef.entityDefToBuild = terrDef;
				terrDef.frameDef = frameDef;
				yield return frameDef;
			}
		}
	}

	public static Blueprint PlaceBlueprintOf(EntityDef sourceDef, IntVec3 loc, IntRot rotation, Faction faction)
	{
		Blueprint blueprint = (Blueprint)ThingMaker.MakeThing(sourceDef.blueprintDef);
		blueprint.SetFactionDirect(faction);
		GenSpawn.Spawn(blueprint, loc, rotation);
		return blueprint;
	}

	public static Frame PlaceBuildingFrameOf(EntityDef sourceDef, IntVec3 loc, IntRot rotation, Faction faction)
	{
		Frame frame = (Frame)ThingMaker.MakeThing(sourceDef.frameDef);
		frame.SetFactionDirect(faction);
		GenSpawn.Spawn(frame, loc, rotation);
		return frame;
	}

	public static bool CanBuildOnTerrain(EntityDef entDef, IntVec3 loc, IntRot rot)
	{
		if (entDef is TerrainDef && !loc.GetTerrain().changeable)
		{
			return false;
		}
		if (entDef.surfaceNeeded == TerrainAffordance.Any)
		{
			return true;
		}
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(loc, rot, entDef.size))
		{
			if (!item.InBounds())
			{
				return false;
			}
			TerrainDef terrainDef2 = Find.TerrainGrid.TerrainAt(item);
			if (!terrainDef2.affordances.Contains(entDef.surfaceNeeded))
			{
				return false;
			}
		}
		return true;
	}
}
