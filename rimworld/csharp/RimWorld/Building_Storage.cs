using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public class Building_Storage : Building, SlotGroupParent
{
	public SlotGroup slotGroup;

	public StorageSettings settings;

	private List<IntVec3> cachedOccupiedSquares;

	public SlotGroup GetSlotGroup()
	{
		return slotGroup;
	}

	public virtual void Notify_ReceivedThing(Thing newItem)
	{
	}

	public virtual void Notify_LostThing(Thing newItem)
	{
	}

	public virtual IEnumerable<IntVec3> AllSlotCells()
	{
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(this))
		{
			yield return item;
		}
	}

	public List<IntVec3> AllSlotCellsListFast()
	{
		return cachedOccupiedSquares;
	}

	public StorageSettings GetStoreSettings()
	{
		return settings;
	}

	public StorageSettings GetParentStoreSettings()
	{
		return def.building.fixedStorageSettings;
	}

	public string SlotYielderLabel()
	{
		return Label;
	}

	public override void PostMake()
	{
		base.PostMake();
		settings = new StorageSettings(this);
		if (def.building.defaultStorageSettings != null)
		{
			settings.CopyFrom(def.building.defaultStorageSettings);
		}
	}

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		slotGroup = new SlotGroup(this);
		cachedOccupiedSquares = AllSlotCells().ToList();
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Deep.LookDeep(ref settings, "settings", this);
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		if (slotGroup != null)
		{
			slotGroup.Notify_ParentDestroying();
		}
		base.Destroy(mode);
	}
}
