using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class SlotGroup
{
	public SlotGroupParent parent;

	public StorageSettings Settings => parent.GetStoreSettings();

	public IEnumerable<Thing> HeldThings
	{
		get
		{
			foreach (IntVec3 c in Cells)
			{
				List<Thing> thingList = Find.ThingGrid.ThingsListAt(c);
				for (int i = 0; i < thingList.Count; i++)
				{
					if (thingList[i].def.EverStoreable)
					{
						yield return thingList[i];
					}
				}
			}
		}
	}

	public IEnumerable<IntVec3> Cells => parent.AllSlotCells();

	public List<IntVec3> CellsList => parent.AllSlotCellsListFast();

	public SlotGroup(SlotGroupParent parent)
	{
		this.parent = parent;
		Find.SlotGroupManager.AddGroup(this);
	}

	public IEnumerator<IntVec3> GetEnumerator()
	{
		foreach (IntVec3 cell in Cells)
		{
			yield return cell;
		}
	}

	public void Notify_AddedCell(IntVec3 sq)
	{
		Find.SlotGroupManager.SetCellFor(sq, this);
	}

	public void Notify_LostCell(IntVec3 sq)
	{
		Find.SlotGroupManager.ClearCellFor(sq, this);
	}

	public void Notify_ParentDestroying()
	{
		Find.SlotGroupManager.RemoveGroup(this);
	}
}
