using Verse;

namespace RimWorld;

public class StorageSettings : Saveable
{
	public SlotGroupParent owner;

	public ThingFilter allowances = new ThingFilter();

	public StoragePriority priority = StoragePriority.Normal;

	public StorageSettings()
	{
	}

	public StorageSettings(SlotGroupParent owner)
	{
		this.owner = owner;
		if (owner != null)
		{
			StorageSettings parentStoreSettings = owner.GetParentStoreSettings();
			if (parentStoreSettings != null)
			{
				priority = parentStoreSettings.priority;
			}
		}
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref priority, "priority", StoragePriority.Unstored);
		Scribe_Deep.LookDeep(ref allowances, "allowances");
	}

	public void SetFrom(StorageSettingsPreset preset)
	{
		allowances.SetFromPreset(preset);
	}

	public void CopyFrom(StorageSettings other)
	{
		priority = other.priority;
		allowances.CopyFrom(other.allowances);
	}

	public bool AllowedToAccept(Thing t)
	{
		if (!allowances.Allows(t))
		{
			return false;
		}
		if (owner != null)
		{
			StorageSettings parentStoreSettings = owner.GetParentStoreSettings();
			if (parentStoreSettings != null && !parentStoreSettings.AllowedToAccept(t))
			{
				return false;
			}
		}
		return true;
	}
}
