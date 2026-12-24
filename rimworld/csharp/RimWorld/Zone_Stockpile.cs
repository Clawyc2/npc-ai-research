using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class Zone_Stockpile : Zone, SlotGroupParent
{
	public StorageSettings settings;

	public SlotGroup slotGroup;

	private static readonly ITab StorageTab = new ITab_Storage();

	public Zone_Stockpile()
	{
	}

	public Zone_Stockpile(StorageSettingsPreset preset)
		: base(preset.PresetName())
	{
		settings = new StorageSettings(this);
		settings.SetFrom(preset);
		slotGroup = new SlotGroup(this);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Deep.LookDeep(ref settings, "settings", this);
		if (Scribe.mode == LoadSaveMode.LoadingVars)
		{
			slotGroup = new SlotGroup(this);
		}
	}

	public override void AddCell(IntVec3 sq)
	{
		base.AddCell(sq);
		if (slotGroup != null)
		{
			slotGroup.Notify_AddedCell(sq);
		}
	}

	public override void RemoveCell(IntVec3 sq)
	{
		base.RemoveCell(sq);
		slotGroup.Notify_LostCell(sq);
	}

	public override void Deregister()
	{
		base.Deregister();
		slotGroup.Notify_ParentDestroying();
	}

	public override IEnumerable<ITab> GetInspectionTabs()
	{
		yield return StorageTab;
	}

	public SlotGroup GetSlotGroup()
	{
		return slotGroup;
	}

	public IEnumerable<IntVec3> AllSlotCells()
	{
		foreach (IntVec3 cell in cells)
		{
			yield return cell;
		}
	}

	public List<IntVec3> AllSlotCellsListFast()
	{
		return cells;
	}

	public StorageSettings GetParentStoreSettings()
	{
		return null;
	}

	public StorageSettings GetStoreSettings()
	{
		return settings;
	}

	public string SlotYielderLabel()
	{
		return zoneName;
	}

	public void Notify_ReceivedThing(Thing newItem)
	{
	}

	public void Notify_LostThing(Thing newItem)
	{
	}
}
