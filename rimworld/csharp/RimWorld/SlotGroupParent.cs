using System.Collections.Generic;
using Verse;

namespace RimWorld;

public interface SlotGroupParent
{
	IEnumerable<IntVec3> AllSlotCells();

	List<IntVec3> AllSlotCellsListFast();

	void Notify_ReceivedThing(Thing newItem);

	void Notify_LostThing(Thing newItem);

	string SlotYielderLabel();

	SlotGroup GetSlotGroup();

	StorageSettings GetStoreSettings();

	StorageSettings GetParentStoreSettings();
}
