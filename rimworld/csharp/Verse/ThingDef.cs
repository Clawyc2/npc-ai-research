using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using VerseBase;

namespace Verse;

public class ThingDef : EntityDef
{
	public Type thingClass;

	public TickerType tickerType;

	public bool useStandardHealth = true;

	public int maxHealth = 1;

	public int stackLimit = 1;

	public List<CompProperties> comps = new List<CompProperties>();

	public bool destroyable = true;

	public List<ThingAmount> killedLeavings = new List<ThingAmount>();

	public bool randomizeRotationOnSpawn;

	public List<DamageMultiplier> damageMultipliers;

	public List<MeleeAttack> meleeAttacks;

	public string graphicPath;

	[Unsaved]
	public Graphic graphic;

	public ColorGenerator colorGenerator = new ColorGenerator_White();

	public DrawerType drawerType;

	public LinkFlags linkFlags;

	public LinkDrawerType linkDrawerType;

	[Unsaved]
	public LinkDrawer linkDrawer;

	public bool castEdgeShadows;

	public float staticSunShadowHeight;

	public ShadowInfo sunShadowInfo;

	[Unsaved]
	public Mesh sunShadowMesh;

	public bool selectable;

	public bool neverMultiSelect;

	public bool isAutoAttackableWorldObject;

	public bool hasTooltip;

	public List<Type> inspectorTabs = new List<Type>();

	[Unsaved]
	public List<ITab> inspectorTabsResolved;

	public bool seeThroughFog;

	public bool drawGUIOverlay;

	public ResourceCountPriority resourceReadoutPriority;

	public bool resourceReadoutAlwaysShow;

	public bool alwaysHaulable;

	public bool designateHaulable;

	public List<ThingCategoryDef> storeCategories = new List<ThingCategoryDef>();

	public bool mineable;

	public bool combatTargetBuilding;

	public SoundDef soundBulletHit;

	public SoundDef soundDrop;

	public SoundDef soundPickup;

	public SoundDef soundInteract;

	public bool saveCompressible;

	public bool isSaveable = true;

	public bool holdsRoof;

	public float fillPercent;

	public bool coversFloor;

	public bool neverOverlapFloors;

	public bool itemSurface;

	public bool blockPlants;

	public float targetHitChanceFactor = 1f;

	public bool blockLight;

	[Unsaved]
	public bool regionBarrier;

	public float basePrice;

	public bool tradersCarry;

	public Type blueprintClass = typeof(Blueprint);

	public string blueprintTexturePath = string.Empty;

	[Unsaved]
	public Material blueprintMat;

	public bool leaveResourcesWhenKilled;

	public TerrainDef leaveTerrain;

	public List<RecipeDef> recipes;

	public EquipmentType equipmentType;

	public bool isGun;

	public VerbProperties verb;

	public TechLevel techLevel;

	public List<string> weaponTags;

	public bool canBeSpawningInventory = true;

	public bool destroyOnDrop;

	public EntityDef entityDefToBuild;

	public ThingDef seed_PlantDefToMake;

	public FoodProperties food;

	public FilthProperties filth;

	public BuildingProperties building;

	public RaceProperties race;

	public ApparelProperties apparel;

	public MoteProperties mote;

	public PlantProperties plant;

	public ProjectileProperties projectile;

	public bool EverHaulable => alwaysHaulable || designateHaulable;

	public bool EverStoreable => storeCategories.Count > 0;

	public bool HasThingIDNumber => true;

	public ThingDef ThingDefToBuild => (ThingDef)entityDefToBuild;

	public bool IsFood => food != null;

	public bool EverTransmitsPower
	{
		get
		{
			for (int i = 0; i < comps.Count; i++)
			{
				if (comps[i].transmitsPower)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool ConnectToPower
	{
		get
		{
			if (EverTransmitsPower)
			{
				return false;
			}
			for (int i = 0; i < comps.Count; i++)
			{
				if (comps[i].compClass == typeof(CompPowerBattery))
				{
					return true;
				}
				if (comps[i].compClass == typeof(CompPowerTrader))
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool CoexistsWithFloors => !neverOverlapFloors && !coversFloor;

	public FillCategory Fillage
	{
		get
		{
			if (fillPercent < 0.01f)
			{
				return FillCategory.None;
			}
			if (fillPercent > 0.99f)
			{
				return FillCategory.Full;
			}
			return FillCategory.Partial;
		}
	}

	public bool MakeFog => Fillage == FillCategory.Full;

	public bool CanOverlapZones
	{
		get
		{
			if (passability == Traversability.Impassable)
			{
				if (category == EntityCategory.Plant)
				{
					return true;
				}
				return false;
			}
			if (itemSurface)
			{
				return false;
			}
			if (typeof(SlotGroupParent).IsAssignableFrom(thingClass))
			{
				return false;
			}
			if ((eType == EntityType.Blueprint || eType == EntityType.Frame) && entityDefToBuild is ThingDef thingDef)
			{
				return thingDef.CanOverlapZones;
			}
			return true;
		}
	}

	public bool CountAsResource => resourceReadoutPriority != ResourceCountPriority.Uncounted;

	public bool BlockPlanting
	{
		get
		{
			if (building != null && building.supportsPlants)
			{
				return false;
			}
			if (blockPlants)
			{
				return true;
			}
			if (category == EntityCategory.Plant)
			{
				return true;
			}
			if (Fillage > FillCategory.None)
			{
				return true;
			}
			if (category == EntityCategory.Building)
			{
				return true;
			}
			return false;
		}
	}

	public override IEnumerable<Tuple<string, string>> DefCardStats
	{
		get
		{
			string type = GetTypeLabel();
			if (!type.NullOrEmpty())
			{
				yield return new Tuple<string, string>("Type".Translate(), type);
			}
			if (isGun && verb != null)
			{
				int damage = verb.projectileDef.projectile.damageAmountBase;
				int burstShotCount = verb.burstShotCount;
				float warmup = verb.warmupTicks.TicksToSeconds();
				float cooldown = verb.cooldownTicks.TicksToSeconds();
				float burstShotFireRate = 60f / verb.ticksBetweenBurstShots.TicksToSeconds();
				float range = verb.range;
				yield return new Tuple<string, string>("Damage".Translate(), damage.ToString());
				yield return new Tuple<string, string>("Accuracy".Translate(), verb.AccuracySummaryString);
				yield return new Tuple<string, string>("WarmupTime".Translate(), warmup.ToString("0.##") + " s");
				yield return new Tuple<string, string>("CooldownTime".Translate(), cooldown.ToString("0.##") + " s");
				if (burstShotCount > 1)
				{
					yield return new Tuple<string, string>("BurstShotCount".Translate(), burstShotCount.ToString());
					yield return new Tuple<string, string>("BurstShotFireRate".Translate(), burstShotFireRate.ToString("0.##") + " rpm");
				}
				yield return new Tuple<string, string>("Range".Translate(), range.ToString("0.##"));
			}
			if (plant != null)
			{
				float growingTime = 1f / (plant.growthPer20kTicks * 1f);
				float fertilityReq = plant.fertilityMin * 100f;
				string lightRequirement = plant.growMinGlow.HumanName();
				bool harvestable = plant.Harvestable;
				bool limitedLifespan = plant.LimitedLifespan;
				float lifeSpan = plant.lifeSpan / 20000;
				string attributes = string.Empty;
				if (harvestable)
				{
					if (!attributes.NullOrEmpty())
					{
						attributes += ", ";
					}
					attributes += "Harvestable".Translate();
				}
				if (limitedLifespan)
				{
					if (!attributes.NullOrEmpty())
					{
						attributes += ", ";
					}
					attributes += "LimitedLifespan".Translate();
				}
				yield return new Tuple<string, string>("GrowingTime".Translate(), growingTime.ToString("0.##") + " " + "Days".Translate());
				yield return new Tuple<string, string>("FertilityRequirement".Translate(), fertilityReq.ToString("0.##") + "%");
				yield return new Tuple<string, string>("LightRequirement".Translate(), lightRequirement);
				if (!attributes.NullOrEmpty())
				{
					yield return new Tuple<string, string>("Attributes".Translate(), attributes);
				}
				if (limitedLifespan)
				{
					yield return new Tuple<string, string>("LifeSpan".Translate(), lifeSpan.ToString("0.##") + " " + "Days".Translate());
				}
			}
			if (food != null)
			{
				float nutrition = food.nutrition;
				string quality = food.quality.HumanName();
				yield return new Tuple<string, string>("Nutrition".Translate(), nutrition.ToString("0.##"));
				yield return new Tuple<string, string>("FoodQuality".Translate(), quality);
			}
			if (race != null)
			{
				float walkSpeed = race.walkSpeed;
				int meatAmount = Mathf.RoundToInt(race.MeatAmount);
				string minFoodQuality = race.minFoodQuality.HumanName();
				string diet = race.diet.HumanName();
				yield return new Tuple<string, string>("WalkSpeedProperty".Translate(), walkSpeed.ToString("0.##"));
				yield return new Tuple<string, string>("MeatAmount".Translate(), meatAmount.ToString());
				yield return new Tuple<string, string>("MinFoodQuality".Translate(), minFoodQuality);
				yield return new Tuple<string, string>("Diet".Translate(), diet);
			}
			if (apparel != null)
			{
				BodyDef body = BodyDefOf.Human;
				IEnumerable<BodyDefPart> apparelParts = from x in body.GetParts()
					where x.depth == BodyPartDepth.Outside && x.groups.Any((string y) => apparel.bodyPartGroups.Contains(y))
					select x;
				StringBuilder sb = new StringBuilder();
				bool first = true;
				foreach (BodyDefPart part in apparelParts.Distinct())
				{
					if (!first)
					{
						sb.Append(", ");
					}
					first = false;
					sb.Append(part.def.label);
				}
				yield return new Tuple<string, string>("Covers".Translate(), sb.ToString());
				int moveSpeed = Mathf.RoundToInt(apparel.moveSpeed * 100f);
				for (int i = 0; i < apparel.damageAbsorption.Count; i++)
				{
					string str = "DamageAbsorption".Translate() + " (" + apparel.damageAbsorption[i].injuryDef.label + ")";
					yield return new Tuple<string, string>(str, ((float)Mathf.RoundToInt(apparel.damageAbsorption[i].absorption * 100f)).ToString("+#;-#") + '%');
				}
				if (moveSpeed != 0)
				{
					yield return new Tuple<string, string>("MoveSpeed".Translate(), moveSpeed.ToString("+#;-#") + '%');
				}
			}
			if (apparel != null || equipmentType != 0)
			{
				int basePrice_ = Mathf.RoundToInt(basePrice);
				yield return new Tuple<string, string>("BasePrice".Translate(), basePrice_.ToString());
			}
		}
	}

	public Material DrawMat(IntRot rot)
	{
		if (graphic != null)
		{
			return graphic.MatAt(rot);
		}
		return drawMat;
	}

	public Mesh DrawMesh(IntRot rot)
	{
		if (graphic != null)
		{
			return graphic.DrawMesh(rot, size, overdraw);
		}
		IntVec2 intVec = size;
		if (overdraw)
		{
			intVec.x += 2;
			intVec.z += 2;
		}
		return MeshPool.gridPlanes[intVec.x, intVec.z];
	}

	public IntVec2 DrawSize(IntRot rot)
	{
		IntVec2 result = ((graphic == null) ? new IntVec2(size.x, size.z) : ((!rot.IsHorizontal) ? new IntVec2(size.x, size.z) : new IntVec2(size.z, size.x)));
		if (overdraw)
		{
			result.x += 2;
			result.z += 2;
		}
		return result;
	}

	public CompProperties CompDefFor<T>() where T : ThingComp
	{
		return comps.FirstOrDefault((CompProperties c) => c.compClass == typeof(T));
	}

	public CompProperties CompDefForAssignableFrom<T>() where T : ThingComp
	{
		return comps.FirstOrDefault((CompProperties c) => typeof(T).IsAssignableFrom(c.compClass));
	}

	public override void PostLoad()
	{
		base.PostLoad();
		if (!graphicPath.NullOrEmpty())
		{
			graphic = GraphicDatabase<Graphic>.GetGraphic(graphicPath, drawColor, baseMaterial);
			if (drawMat == BaseContent.BadMat)
			{
				drawMat = graphic.MatFront;
			}
			if (uiIcon == BaseContent.BadTex)
			{
				uiIcon = (Texture2D)graphic.MatFront.mainTexture;
			}
		}
		if (category == EntityCategory.Building && building == null)
		{
			building = new BuildingProperties();
		}
		foreach (Type inspectorTab in inspectorTabs)
		{
			if (inspectorTabsResolved == null)
			{
				inspectorTabsResolved = new List<ITab>();
			}
			inspectorTabsResolved.Add(ITabManager.GetSharedInstance(inspectorTab));
		}
		if (linkDrawer == null)
		{
			linkDrawer = LinkDrawers.GetOfType(linkDrawerType);
		}
		if (blueprintTexturePath != string.Empty)
		{
			blueprintMat = MaterialPool.MatFrom(blueprintTexturePath, MatBases.MetaOverlay);
		}
		if (sunShadowInfo != null)
		{
			sunShadowMesh = MeshMakerShadows.NewShadowMesh(sunShadowInfo);
		}
		if (passability == Traversability.Impassable || eType == EntityType.Door)
		{
			regionBarrier = true;
		}
		if (building != null)
		{
			building.PostLoadSpecial(this);
		}
		if (race != null)
		{
			race.PostLoadSpecial();
		}
	}

	public override void ResolveReferences()
	{
		base.ResolveReferences();
		if (building != null)
		{
			building.ResolveReferencesSpecial();
		}
		if (soundBulletHit == null)
		{
			soundBulletHit = SoundDef.Named("BulletImpactGround");
		}
		if (soundDrop == null)
		{
			soundDrop = SoundDef.Named("Standard_Drop");
		}
		if (soundPickup == null)
		{
			soundPickup = SoundDef.Named("Standard_Pickup");
		}
		if (soundInteract == null)
		{
			soundPickup = SoundDef.Named("Standard_Pickup");
		}
	}

	public override IEnumerable<string> ConfigErrors()
	{
		foreach (string item in base.ConfigErrors())
		{
			yield return item;
		}
		if (char.IsNumber(defName[defName.Length - 1]))
		{
			yield return "defName " + defName + " ends with a numerical digit, which is not allowed on ThingDefs.";
		}
		if (thingClass == null)
		{
			yield return defName + " has null thingClass.";
		}
		if (comps.Count > 0 && !typeof(ThingWithComponents).IsAssignableFrom(thingClass))
		{
			yield return defName + " has components but it's thingClass is not a ThingWithComponents";
		}
		if (ConnectToPower && drawerType == DrawerType.RealtimeOnly && eType != EntityType.Frame)
		{
			yield return defName + " connects to power but does not add to map mesh. Will not create wire meshes.";
		}
		if (!useStandardHealth && base.Flammable && eType != EntityType.Pawn)
		{
			yield return defName + " is flammable but does not use standard health.";
		}
		foreach (ThingAmount cost in costList)
		{
			if (cost.count == 0)
			{
				yield return string.Concat("Cost in ", cost.thingDef, " is zero.");
			}
		}
		if (Fillage == FillCategory.Full && category != EntityCategory.Building)
		{
			yield return defName + " gives full cover but is not a building.";
		}
		if (comps.Any((CompProperties c) => c.compClass == typeof(CompPowerTrader)) && drawerType == DrawerType.MapMeshOnly)
		{
			yield return defName + " has PowerTrader comp but does not draw real time. It won't draw a needs-power overlay.";
		}
		if (drawerType == DrawerType.RealtimeOnly && linkDrawer != null)
		{
			yield return defName + " does not add to map mesh but has a link drawer. Link drawers can  only work on the map mesh.";
		}
		if (equipmentType != 0 && techLevel == TechLevel.Undefined)
		{
			yield return defName + " has no tech level.";
		}
		if (tradersCarry && basePrice < 0.01f)
		{
			yield return defName + " has tradersCarry but has a price of zero.";
		}
		if (thingClass == typeof(Bullet) && projectile.damageDef == null)
		{
			yield return defName + " is a bullet but has no damageDef.";
		}
		if (destroyOnDrop && !menuHidden)
		{
			yield return defName + " has destroyOnDrop but not menuHidden.";
		}
		if (damageMultipliers != null)
		{
			foreach (DamageMultiplier mult in damageMultipliers)
			{
				if (damageMultipliers.Where((DamageMultiplier m) => m.damageDef == mult.damageDef).Count() > 1)
				{
					yield return defName + " has multiple damage multipliers for damageDef " + mult.damageDef;
					break;
				}
			}
		}
		if (building == null)
		{
			yield break;
		}
		foreach (string item2 in building.ErrorCheck(this))
		{
			yield return item2;
		}
	}

	public static ThingDef Named(string defName)
	{
		return DefDatabase<ThingDef>.GetNamed(defName);
	}

	private string GetTypeLabel()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (isGun && verb != null)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append("GunType".Translate());
		}
		if (plant != null)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append("PlantType".Translate());
		}
		if (food != null)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append("FoodType".Translate());
		}
		if (race != null)
		{
			if (race.humanoid)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append("HumanType".Translate());
			}
			if (race.IsAnimal)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append("AnimalType".Translate());
			}
			if (race.mechanoid)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append("MechanoidType".Translate());
			}
		}
		return stringBuilder.ToString();
	}
}
