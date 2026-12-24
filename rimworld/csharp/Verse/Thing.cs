using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using RimWorld;
using UnityEngine;
using VerseBase;

namespace Verse;

public class Thing : Entity, LoadReferenceable, Saveable, Selectable
{
	public ThingDef def;

	public int thingIDNumber = -1;

	private ThingState thingStateInt = ThingState.Unspawned;

	private IntVec3 positionInt = IntVec3.zero;

	public IntRot rotation = default(IntRot);

	public int health;

	public int stackCount = 1;

	public ThingContainer holder;

	protected Faction factionInt;

	public List<AttachableThing> attachments;

	public bool Destroyed => thingStateInt == ThingState.Destroyed;

	public bool SpawnedInWorld => thingStateInt == ThingState.Spawned;

	public IntVec3 Position
	{
		get
		{
			return positionInt;
		}
		set
		{
			if (value == positionInt)
			{
				return;
			}
			if (ListerThings.ShouldEverList(def))
			{
				RegionGrid regionGrid = Find.RegionGrid;
				if (regionGrid != null)
				{
					Region region = null;
					if (positionInt.InBounds())
					{
						region = regionGrid.GetValidRegionAt(positionInt);
					}
					Region region2 = null;
					if (value.InBounds())
					{
						region2 = regionGrid.GetValidRegionAt(value);
					}
					if (region2 != region)
					{
						region?.ListerThings.Remove(this);
						region2?.ListerThings.Add(this);
					}
				}
			}
			ThingGrid thingGrid = Find.ThingGrid;
			if (thingGrid != null)
			{
				thingGrid.Deregister(this);
				positionInt = value;
				thingGrid.Register(this);
			}
			if (attachments != null)
			{
				for (int i = 0; i < attachments.Count; i++)
				{
					attachments[i].Position = value;
				}
			}
		}
	}

	public IntVec3 PositionCarried
	{
		get
		{
			if (holder != null)
			{
				if (holder.owner == null)
				{
					Log.Error(string.Concat("Holder of ", this, " has null owner."));
					return Position;
				}
				if (holder.owner is Pawn_CarryHands pawn_CarryHands)
				{
					return pawn_CarryHands.pawn.Position;
				}
				Log.Error(string.Concat("Holder of ", this, " is not a CarryHands; it is a ", holder.owner.GetType().ToString(), ": ", holder.ToString()));
				return Position;
			}
			return Position;
		}
	}

	public Faction Faction => factionInt;

	public string ThingID
	{
		get
		{
			if (def.HasThingIDNumber)
			{
				return def.defName + thingIDNumber;
			}
			return def.defName;
		}
		set
		{
			thingIDNumber = IDNumberFromThingID(value);
		}
	}

	public IntVec2 RotatedSize
	{
		get
		{
			if (!rotation.IsHorizontal)
			{
				return def.size;
			}
			return new IntVec2(def.size.z, def.size.x);
		}
	}

	public override string Label
	{
		get
		{
			if (stackCount == 1)
			{
				return def.label;
			}
			return def.label + " x" + stackCount;
		}
	}

	public override string LabelShort => def.label;

	public virtual Mesh DrawMesh => def.DrawMesh(rotation);

	public virtual Vector3 DrawPos => this.TrueCenter();

	public virtual float DrawAngle
	{
		get
		{
			if (def.graphic == null || def.graphic.ShouldDrawRotated)
			{
				return rotation.AsAngle;
			}
			return 0f;
		}
	}

	public virtual BeautyCategory Beauty => def.beauty;

	public virtual bool EdibleNow => def.IsFood;

	public static int IDNumberFromThingID(string thingID)
	{
		string value = Regex.Match(thingID, "\\d+$").Value;
		int result = 0;
		try
		{
			result = Convert.ToInt32(value);
		}
		catch (Exception ex)
		{
			Log.Error("Could not convert id number from thingID=" + thingID + ", numString=" + value + " Exception=" + ex.ToString());
		}
		return result;
	}

	public virtual Material DrawMat(IntRot rot)
	{
		if (def.folderDrawMats != null && def.folderDrawMats.Count > 0)
		{
			if (def.folderDrawMats.Count == 1)
			{
				return def.folderDrawMats[0];
			}
			int num = thingIDNumber % def.folderDrawMats.Count;
			if (num < 0)
			{
				num *= -1;
			}
			return def.folderDrawMats[num];
		}
		return def.DrawMat(rot);
	}

	public virtual void PostMake()
	{
		ThingIDCounter.GiveIDTo(this);
		if (def.useStandardHealth)
		{
			health = def.maxHealth;
		}
	}

	public string GetUniqueLoadID()
	{
		return ThingID;
	}

	public override void SpawnSetup()
	{
		if (Destroyed)
		{
			Log.Error(string.Concat("Spawning destroyed thing ", this, " at ", Position));
			if (health <= 0)
			{
				health = 1;
			}
		}
		if (SpawnedInWorld)
		{
			Log.Error(string.Concat("Tried to spawn already-spawned thing ", this, " at ", Position));
			return;
		}
		thingStateInt = ThingState.Spawned;
		if (Find.TickManager != null)
		{
			Find.TickManager.RegisterAllTickabilityFor(this);
		}
		Find.Map.listerThings.Add(this);
		if (def.passability != Traversability.Impassable)
		{
			Find.RegionGrid.GetValidRegionAt(Position)?.ListerThings.Add(this);
			if (def.size == IntVec2.one && !Position.Walkable())
			{
				RegisterInAdjacentRegions();
			}
		}
		if (def.drawerType != 0)
		{
			if (def.size.x > 1 || def.size.z > 1)
			{
				foreach (IntVec3 item in GenAdj.CellsOccupiedBy(this))
				{
					Find.Map.mapDrawer.MapChanged(item, MapChangeType.Things);
				}
			}
			else
			{
				Find.Map.mapDrawer.MapChanged(Position, MapChangeType.Things);
			}
		}
		if (def.drawerType != DrawerType.MapMeshOnly)
		{
			Find.DrawManager.RegisterDrawable(this);
		}
		if (def.hasTooltip)
		{
			Find.TooltipGiverList.RegisterTooltipGiver(this);
		}
		if (def.linkDrawer != null)
		{
			LinkGrid.Notify_LinkerCreatedOrDestroyed(this);
			Find.MapDrawer.MapChanged(Position, MapChangeType.Things, regenAdjacentSquares: true, regenAdjacentSections: false);
		}
		if (!def.CanOverlapZones)
		{
			Find.ZoneManager.Notify_NoZoneOverlapThingSpawned(this);
		}
		if (def.regionBarrier)
		{
			RegionDirtyer.Notify_BarrierSpawned(this);
		}
		if (def.pathCost != 0 || def.passability == Traversability.Impassable)
		{
			Find.PathGrid.RecalculatePerceivedPathCostUnderThing(this);
		}
		if (def.passability == Traversability.Impassable)
		{
			Reachability.ClearReachabilityCache();
		}
		Find.CoverGrid.Register(this);
	}

	public override void DeSpawn()
	{
		if (Destroyed)
		{
			Log.Error(string.Concat("Tried to despawn ", this, " which is already destroyed."));
			return;
		}
		if (!SpawnedInWorld)
		{
			Log.Error(string.Concat("Tried to despawn ", this, " which is not spawned."));
			return;
		}
		Find.Map.listerThings.Remove(this);
		if (def.passability != Traversability.Impassable)
		{
			Find.RegionGrid.GetValidRegionAt(Position)?.ListerThings.Remove(this);
			if (def.size == IntVec2.one && !Position.Walkable())
			{
				DeregisterInAdjacentRegions();
			}
		}
		Find.ThingGrid.Deregister(this);
		Find.CoverGrid.DeRegister(this);
		if (def.hasTooltip)
		{
			Find.TooltipGiverList.DeregisterTooltipGiver(this);
		}
		if (def.linkDrawer != null)
		{
			LinkGrid.Notify_LinkerCreatedOrDestroyed(this);
			Find.MapDrawer.MapChanged(Position, MapChangeType.Things, regenAdjacentSquares: true, regenAdjacentSections: false);
		}
		Find.Selector.Deselect(this);
		if (def.drawerType != 0)
		{
			foreach (IntVec3 item in GenAdj.CellsOccupiedBy(this))
			{
				Find.Map.mapDrawer.MapChanged(item, MapChangeType.Things);
			}
		}
		if (def.drawerType != DrawerType.MapMeshOnly)
		{
			Find.DrawManager.DeRegisterDrawable(this);
		}
		if (def.regionBarrier)
		{
			RegionDirtyer.Notify_BarrierDespawned(this);
		}
		if (def.pathCost != 0 || def.passability == Traversability.Impassable)
		{
			Find.PathGrid.RecalculatePerceivedPathCostUnderThing(this);
		}
		if (def.passability == Traversability.Impassable)
		{
			Reachability.ClearReachabilityCache();
		}
		Find.TickManager.DeRegisterAllTickabilityFor(this);
		thingStateInt = ThingState.Unspawned;
	}

	public virtual void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		if (!def.destroyable)
		{
			Log.Error("Tried to destroy non-destroyable thing " + this);
			return;
		}
		if (Destroyed)
		{
			Log.Error("Tried to destroy already-destroyed thing " + this);
			return;
		}
		if (SpawnedInWorld)
		{
			DeSpawn();
		}
		thingStateInt = ThingState.Destroyed;
		if (def.designateHaulable || def.category == EntityCategory.Building)
		{
			Find.DesignationManager.RemoveAllDesignationsAt(Position);
		}
		if (def.eType == EntityType.Pawn)
		{
			Find.DesignationManager.RemoveAllDesignationsOn(this);
		}
		if (attachments != null)
		{
			for (int num = attachments.Count - 1; num >= 0; num--)
			{
				attachments[num].Destroy();
			}
		}
		if (Find.ThingOverlays != null)
		{
			Find.Selector.Deselect(this);
		}
		if (holder != null)
		{
			holder.Notify_DestroyingContainedItem(this);
		}
		Find.Reservations.ReleaseAllForTarget(this);
		GenLeaving.DoItemLeavingsFor(this, mode);
		if (mode != DestroyMode.Kill)
		{
			return;
		}
		foreach (ThingAmount filthLeaving in def.filthLeavings)
		{
			foreach (IntVec3 item in GenAdj.CellsOccupiedBy(this))
			{
				FilthMaker.MakeFilth(item, filthLeaving.thingDef, filthLeaving.count);
			}
		}
	}

	private void RegisterInAdjacentRegions()
	{
		for (int i = 0; i < 8; i++)
		{
			IntVec3 intVec = positionInt + GenAdj.AdjacentSquares[i];
			if (intVec.InBounds())
			{
				Region validRegionAt = Find.RegionGrid.GetValidRegionAt(intVec);
				if (validRegionAt != null && !validRegionAt.ListerThings.Contains(this))
				{
					validRegionAt.ListerThings.Add(this);
				}
			}
		}
	}

	private void DeregisterInAdjacentRegions()
	{
		for (int i = 0; i < 8; i++)
		{
			IntVec3 intVec = positionInt + GenAdj.AdjacentSquares[i];
			if (intVec.InBounds())
			{
				Region validRegionAt = Find.RegionGrid.GetValidRegionAt(intVec);
				if (validRegionAt != null && validRegionAt.ListerThings.Contains(this))
				{
					validRegionAt.ListerThings.Remove(this);
				}
			}
		}
	}

	public virtual void ExposeData()
	{
		Scribe_Defs.LookDef(ref def, "def");
		if (def.HasThingIDNumber)
		{
			string value = ThingID;
			Scribe_Values.LookValue(ref value, "id");
			ThingID = value;
		}
		Scribe_Values.LookValue(ref positionInt, "pos");
		Scribe_Values.LookValue(ref rotation, "rot", IntRot.north);
		if (def.useStandardHealth)
		{
			Scribe_Values.LookValue(ref health, "health", 0);
		}
		if (def.stackLimit > 1)
		{
			Scribe_Values.LookValue(ref stackCount, "stackCount", 0, forceSave: true);
		}
		string factionName = ((factionInt == null) ? "null" : factionInt.name);
		Scribe_Values.LookValue(ref factionName, "faction", "null");
		if (Scribe.mode == LoadSaveMode.LoadingVars)
		{
			factionInt = Find.FactionManager.AllFactions.FirstOrDefault((Faction fa) => fa.name == factionName);
		}
	}

	public virtual void Draw()
	{
		DrawAt(DrawPos);
	}

	public virtual void DrawAt(Vector3 drawLoc)
	{
		Graphics.DrawMesh(rotation: (def.graphic != null) ? Quaternion.identity : rotation.AsQuat, mesh: DrawMesh, position: drawLoc, material: DrawMat(rotation), layer: 0);
		if (def.sunShadowInfo != null && !Find.RoofGrid.Roofed(drawLoc.ToIntVec3()))
		{
			Vector3 position = drawLoc + def.sunShadowInfo.offset;
			position.y = Altitudes.AltitudeFor(AltitudeLayer.Shadows);
			Graphics.DrawMesh(def.sunShadowMesh, position, Quaternion.identity, MatBases.SunShadowFade, 0);
		}
	}

	public virtual void PrintOnto(SectionLayer layer)
	{
		Vector3 vector = this.TrueCenter();
		if (def.linkDrawer != null)
		{
			def.linkDrawer.PrintOnto(layer, this);
		}
		else
		{
			Vector2 size;
			bool flipUv;
			if (def.graphic == null || def.graphic.ShouldDrawRotated)
			{
				size = def.size.ToVector2();
				flipUv = false;
			}
			else
			{
				size = (rotation.IsHorizontal ? new Vector2(def.size.z, def.size.x) : def.size.ToVector2());
				flipUv = rotation == IntRot.west;
			}
			if (def.overdraw)
			{
				size.x += 2f;
				size.y += 2f;
			}
			Printer_Plane.PrintPlane(layer, vector, size, DrawMat(rotation), DrawAngle, flipUv);
		}
		if (def.sunShadowInfo != null)
		{
			Vector3 center = vector;
			center.y = Altitudes.AltitudeFor(AltitudeLayer.Shadows);
			Printer_Shadow.PrintShadow(layer, center, def.sunShadowInfo);
		}
	}

	public virtual void DrawGUIOverlay()
	{
		GenWorldUI.DrawThingLabelStackCount(this);
	}

	public virtual void DrawExtraSelectionOverlays()
	{
		if (def.specialDisplayRadius > 0.1f)
		{
			GenDraw.DrawRadiusRing(Position, def.specialDisplayRadius);
		}
	}

	public virtual string GetInspectString()
	{
		return string.Empty;
	}

	public virtual IEnumerable<Command> GetCommands()
	{
		yield break;
	}

	public virtual IEnumerable<FloatMenuOption> GetFloatMenuChoicesFor(Pawn myPawn)
	{
		yield break;
	}

	public void TakeDamage(DamageInfo dinfo)
	{
		if (Destroyed)
		{
			return;
		}
		Find.StoryWatcher.watcherDamage.Notify_DamageTaken(this, dinfo);
		if (def.damageMultipliers != null)
		{
			for (int i = 0; i < def.damageMultipliers.Count; i++)
			{
				if (def.damageMultipliers[i].damageDef == dinfo.Def)
				{
					int newAmount = Mathf.RoundToInt((float)dinfo.Amount * def.damageMultipliers[i].multiplier);
					dinfo.ForceSetAmount(newAmount);
				}
			}
		}
		ApplyDamage(dinfo);
	}

	protected virtual void ApplyDamage(DamageInfo dinfo)
	{
		if (dinfo.Def == DamageTypeDefOf.Flame)
		{
			this.TryIgnite(Rand.Range(0.15f, 0.25f));
		}
		if (def.useStandardHealth && dinfo.Def != DamageTypeDefOf.Healing && dinfo.Def != DamageTypeDefOf.Stun && dinfo.Def != DamageTypeDefOf.EMP)
		{
			health -= dinfo.Amount;
			if (health <= 0)
			{
				Destroy(DestroyMode.Kill);
			}
		}
	}

	public virtual bool CanStackWith(Thing other)
	{
		return def == other.def;
	}

	public virtual bool TryAbsorbStack(Thing other)
	{
		if (!CanStackWith(other))
		{
			return false;
		}
		int num = Mathf.Min(other.stackCount, def.stackLimit - stackCount);
		stackCount += num;
		other.stackCount -= num;
		if (other.stackCount <= 0)
		{
			other.Destroy();
			return true;
		}
		return false;
	}

	public virtual Thing SplitOff(int count)
	{
		if (count >= stackCount)
		{
			if (count > stackCount)
			{
				Log.Error(string.Concat("Tried to split off ", count, " of ", this, " but there are only ", stackCount));
			}
			if (SpawnedInWorld)
			{
				DeSpawn();
			}
			return this;
		}
		Thing thing = ThingMaker.MakeThing(def);
		thing.stackCount = count;
		stackCount -= count;
		return thing;
	}

	public Thing GetAttachment(EntityType AttachType)
	{
		if (attachments != null)
		{
			for (int i = 0; i < attachments.Count; i++)
			{
				if (attachments[i].def.eType == AttachType)
				{
					return attachments[i];
				}
			}
		}
		return null;
	}

	public bool HasAttachment(EntityType AttachType)
	{
		return GetAttachment(AttachType) != null;
	}

	public virtual TipSignal GetTooltip()
	{
		string text = Label;
		if (def.useStandardHealth)
		{
			string text2 = text;
			text = text2 + "\n" + "TipHealth".Translate() + ":  " + health + " / " + def.maxHealth;
		}
		if (attachments != null)
		{
			for (int i = 0; i < attachments.Count; i++)
			{
				text += attachments[i].InfoStringAddon;
			}
		}
		return new TipSignal(text, thingIDNumber * 251235);
	}

	public virtual bool BlocksPawn(Pawn p)
	{
		return def.passability == Traversability.Impassable;
	}

	public void SetPositionDirect(IntVec3 newPos)
	{
		positionInt = newPos;
	}

	public void SetFactionDirect(Faction newFaction)
	{
		factionInt = newFaction;
	}

	public virtual float Eaten(float nutritionWanted, Pawn eater)
	{
		if (!EdibleNow)
		{
			Log.Error(string.Concat(eater, " ate non-edible ", this));
			return 0f;
		}
		int num = Mathf.CeilToInt(nutritionWanted / def.food.nutrition);
		if (num >= stackCount)
		{
			num = stackCount;
			Destroy();
		}
		else
		{
			SplitOff(num);
		}
		return (float)num * def.food.nutrition;
	}

	public override string ToString()
	{
		return ThingID;
	}

	public override int GetHashCode()
	{
		return thingIDNumber.GetHashCode();
	}
}
