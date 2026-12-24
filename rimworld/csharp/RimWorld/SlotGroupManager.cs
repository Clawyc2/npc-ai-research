using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public class SlotGroupManager
{
	private List<SlotGroup> allGroups = new List<SlotGroup>();

	private SlotGroup[,,] groupGrid;

	public IEnumerable<SlotGroup> AllGroups
	{
		get
		{
			foreach (SlotGroup allGroup in allGroups)
			{
				yield return allGroup;
			}
		}
	}

	public List<SlotGroup> AllGroupsListFast => allGroups;

	public IEnumerable<IntVec3> AllSlots => from gr in allGroups
		from sq in gr.Cells
		select sq;

	public SlotGroupManager()
	{
		groupGrid = new SlotGroup[Find.Map.Size.x, Find.Map.Size.y, Find.Map.Size.z];
	}

	public void AddGroup(SlotGroup newGroup)
	{
		if (allGroups.Contains(newGroup))
		{
			Log.Error("Double-added slot group. Building is " + newGroup.parent);
			return;
		}
		if (allGroups.Where((SlotGroup g) => g.parent == newGroup.parent).Any())
		{
			Log.Error("Added slot group with a building matching an existing one. Building is " + newGroup.parent);
			return;
		}
		allGroups.Add(newGroup);
		foreach (IntVec3 item in newGroup)
		{
			SetCellFor(item, newGroup);
		}
	}

	public void RemoveGroup(SlotGroup oldGroup)
	{
		if (!allGroups.Contains(oldGroup))
		{
			Log.Error("Removing slot group that isn't registered.");
			return;
		}
		allGroups.Remove(oldGroup);
		foreach (IntVec3 item in oldGroup)
		{
			groupGrid[item.x, item.y, item.z] = null;
		}
	}

	public SlotGroup SlotGroupAt(IntVec3 loc)
	{
		return groupGrid[loc.x, loc.y, loc.z];
	}

	public void SetCellFor(IntVec3 sq, SlotGroup group)
	{
		if (SlotGroupAt(sq) != null)
		{
			Log.Error(string.Concat(group, " overwriting slot group square ", sq, " of ", SlotGroupAt(sq)));
		}
		groupGrid[sq.x, sq.y, sq.z] = group;
	}

	public void ClearCellFor(IntVec3 sq, SlotGroup group)
	{
		if (SlotGroupAt(sq) != group)
		{
			Log.Error(string.Concat(group, " clearing group grid square ", sq, " containing ", SlotGroupAt(sq)));
		}
		groupGrid[sq.x, sq.y, sq.z] = null;
	}
}
