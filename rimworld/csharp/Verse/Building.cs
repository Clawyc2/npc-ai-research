using RimWorld;
using Verse.Sound;

namespace Verse;

public class Building : ThingWithComponents
{
	private Sustainer sustainerAmbient;

	public IntVec3 InteractionCell => InteractionCellWhenAt(def, base.Position, rotation);

	public CompPower PowerComp => GetComp<CompPower>();

	public virtual bool TransmitsPower => PowerComp?.def.transmitsPower ?? false;

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		Find.ListerBuildings.Add(this);
		if (def.coversFloor)
		{
			Find.MapDrawer.MapChanged(base.Position, MapChangeType.Terrain, regenAdjacentSquares: true, regenAdjacentSections: false);
		}
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(this))
		{
			Find.MapDrawer.MapChanged(item, MapChangeType.Buildings);
			Find.GlowGrid.MarkGlowGridDirty(item);
		}
		if (def.category == EntityCategory.Building)
		{
			Find.BuildingGrid.Register(this);
		}
		if (base.Faction == Faction.OfColony && def.building != null && def.building.spawnedConceptLearnOpportunity != null)
		{
			Find.ConceptTracker.TeachOpportunity(def.building.spawnedConceptLearnOpportunity, OpportunityType.GoodToKnow);
		}
		AutoHomeRegionMaker.Notify_BuildingSpawned(this);
		if (def.building != null && !def.building.soundAmbient.NullOrUndefined())
		{
			SoundInfo info = SoundInfo.InWorld(this);
			sustainerAmbient = def.building.soundAmbient.TrySpawnSustainer(info);
		}
	}

	public override void DeSpawn()
	{
		base.DeSpawn();
		if (sustainerAmbient != null)
		{
			sustainerAmbient.End();
		}
		if (def.category == EntityCategory.Building)
		{
			Find.BuildingGrid.DeRegister(this);
		}
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(this))
		{
			MapChangeType mapChangeType = MapChangeType.Buildings;
			if (def.coversFloor)
			{
				mapChangeType |= MapChangeType.Terrain;
			}
			Find.Map.mapDrawer.MapChanged(item, mapChangeType);
			Find.GlowGrid.MarkGlowGridDirty(item);
		}
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		base.Destroy(mode);
		if (def.MakeFog)
		{
			Find.FogGrid.Notify_FogBlockerDestroyed(base.Position);
		}
		if (def.holdsRoof)
		{
			RoofCollapseChecker.Notify_RoofHolderDestroyed(this);
		}
		if (def.leaveTerrain != null && Map.Initialized)
		{
			foreach (IntVec3 item in GenAdj.CellsOccupiedBy(this))
			{
				Find.TerrainGrid.SetTerrain(item, def.leaveTerrain);
			}
		}
		Find.ListerBuildings.Remove(this);
	}

	public override void Draw()
	{
		if (health < def.maxHealth && def.useStandardHealth)
		{
			OverlayDrawer.DrawOverlay(this, OverlayTypes.Damaged);
		}
		if (def.drawerType == DrawerType.RealtimeOnly)
		{
			base.Draw();
		}
		Comps_Draw();
	}

	public static IntVec3 InteractionCellWhenAt(EntityDef tDef, IntVec3 loc, IntRot rot)
	{
		IntVec3 intVec = tDef.interactionSquareOffset.RotatedBy(rot);
		return loc + intVec;
	}
}
