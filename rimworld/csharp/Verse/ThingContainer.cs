using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse.Sound;

namespace Verse;

public class ThingContainer : Saveable
{
	public ThingContainerGiver owner;

	protected List<Thing> contents = new List<Thing>();

	private int maxNumStacks = 99999;

	public IEnumerable<Thing> Contents => contents;

	public bool Empty => contents.Count == 0;

	public int TotalStackCount => contents.Sum((Thing t) => t.stackCount);

	public int AvailableStackSpace
	{
		get
		{
			if (maxNumStacks == 1 && contents.Count == 1)
			{
				return contents[0].def.stackLimit - contents[0].stackCount;
			}
			return 99999;
		}
	}

	public string ContentsString
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < contents.Count; i++)
			{
				if (i != 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(contents[i].Label);
			}
			return stringBuilder.ToString();
		}
	}

	public ThingContainer()
	{
		maxNumStacks = 99999;
	}

	public ThingContainer(ThingContainerGiver owner)
	{
		this.owner = owner;
	}

	public ThingContainer(ThingContainerGiver owner, bool oneStackOnly)
		: this(owner)
	{
		maxNumStacks = (oneStackOnly ? 1 : 99999);
	}

	public IEnumerator<Thing> GetEnumerator()
	{
		return contents.GetEnumerator();
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref maxNumStacks, "maxStacks", 0);
		Scribe_Collections.LookList(ref contents, "contents", LookMode.Deep);
		if (Scribe.mode != LoadSaveMode.LoadingVars)
		{
			return;
		}
		foreach (Thing content in contents)
		{
			content.holder = this;
		}
	}

	public void ThingContainerTick()
	{
		for (int num = contents.Count - 1; num >= 0; num--)
		{
			if (contents[num].def.tickerType == TickerType.Normal)
			{
				contents[num].Tick();
			}
		}
	}

	public void Clear()
	{
		contents.Clear();
	}

	public void DestroyContents()
	{
		for (int i = 0; i < contents.Count; i++)
		{
			contents[i].Destroy();
		}
		Clear();
	}

	public Thing OnlyOrNull()
	{
		if (contents.Count == 0)
		{
			return null;
		}
		if (contents.Count == 1)
		{
			return contents[0];
		}
		Log.Error("OnlyOrNull is only allowed when there is at most one item in the container.");
		return contents[0];
	}

	public bool CanAcceptAnyOf(Thing item)
	{
		return contents.Count < maxNumStacks;
	}

	public bool TryAdd(Thing item, int count)
	{
		int count2 = Mathf.Min(count, AvailableStackSpace);
		Thing item2 = item.SplitOff(count2);
		return TryAdd(item2);
	}

	public bool TryAdd(Thing item)
	{
		if (item.stackCount > AvailableStackSpace)
		{
			Log.Error("Add item with stackCount=" + item.stackCount + " with only " + AvailableStackSpace + " in container. Splitting and adding...");
			return TryAdd(item, AvailableStackSpace);
		}
		SlotGroupUtility.Notify_TakingThing(item);
		if (item.def.stackLimit > 1)
		{
			foreach (Thing content in contents)
			{
				if (content.def == item.def)
				{
					int num = item.stackCount;
					if (num > AvailableStackSpace)
					{
						num = AvailableStackSpace;
					}
					content.stackCount += num;
					item.stackCount -= num;
				}
				if (item.stackCount <= 0)
				{
					item.Destroy();
					return true;
				}
			}
		}
		if (contents.Count >= maxNumStacks)
		{
			return false;
		}
		if (item.SpawnedInWorld)
		{
			item.DeSpawn();
		}
		if (item.HasAttachment(EntityType.Fire))
		{
			item.GetAttachment(EntityType.Fire).Destroy();
		}
		item.holder = this;
		contents.Add(item);
		if (item is Pawn pawn && !pawn.Incapacitated)
		{
			Find.Reservations.ReleaseAllClaimedBy(pawn);
			pawn.stances.CancelActionIfPossible();
			pawn.jobs.StopAll();
			pawn.pather.StopDead();
			if (pawn.playerController != null && pawn.playerController.Drafted)
			{
				pawn.playerController.Drafted = false;
			}
		}
		return true;
	}

	public bool Contains(Thing item)
	{
		return contents.Contains(item);
	}

	public void Remove(Thing item)
	{
		contents.Remove(item);
	}

	public void RemoveAll(Predicate<Thing> match)
	{
		contents.RemoveAll(match);
	}

	public void TransferToContainer(Thing item, ThingContainer otherContainer, int stackCount)
	{
		Thing thing = item.SplitOff(stackCount);
		if (Contains(thing))
		{
			Remove(thing);
		}
		otherContainer.TryAdd(thing);
		Find.DesignationManager.RemoveAllDesignationsOn(thing);
		if (otherContainer.owner is Thing thing2)
		{
			item.def.soundPickup.PlayOneShot(thing2.Position);
		}
	}

	public bool TryDrop(Thing thing, IntVec3 dropLoc, ThingPlaceMode mode, int count, out Thing resultingThing)
	{
		if (thing.stackCount < count)
		{
			Log.Error(string.Concat("Tried to drop ", count, " of ", thing, " while only having ", thing.stackCount));
			count = thing.stackCount;
		}
		if (count == thing.stackCount)
		{
			if (GenDrop.TryDropSpawn(thing, dropLoc, mode, out resultingThing))
			{
				contents.Remove(thing);
				return true;
			}
			return false;
		}
		Thing thing2 = thing.SplitOff(count);
		if (GenDrop.TryDropSpawn(thing2, dropLoc, mode, out resultingThing))
		{
			return true;
		}
		thing.stackCount += thing2.stackCount;
		return false;
	}

	public bool TryDrop(Thing thing, ThingPlaceMode mode, out Thing resultingThing)
	{
		Thing thing2 = owner as Thing;
		if (thing2 == null)
		{
			Log.Error(string.Concat("Cannot drop ", thing, " without a dropLoc and with non-Thing owner ", owner, ". Attempting recovery..."));
			if (!(owner is Pawn_CarryHands pawn_CarryHands))
			{
				thing.Destroy();
				resultingThing = null;
				return false;
			}
			thing2 = pawn_CarryHands.pawn;
		}
		return TryDrop(thing, thing2.Position, mode, out resultingThing);
	}

	public bool TryDrop(Thing thing, IntVec3 dropLoc, ThingPlaceMode mode, out Thing resultingThing)
	{
		if (!contents.Contains(thing))
		{
			Log.Error(string.Concat(owner, " container tried to drop  ", thing, " which it didn't contain."));
			resultingThing = null;
			return false;
		}
		if (GenDrop.TryDropSpawn(thing, dropLoc, mode, out resultingThing))
		{
			contents.Remove(thing);
			return true;
		}
		return false;
	}

	public bool TryDropAll(IntVec3 dropLoc, ThingPlaceMode mode)
	{
		for (int num = contents.Count - 1; num >= 0; num--)
		{
			if (!TryDrop(contents[num], dropLoc, mode, out var _))
			{
				return false;
			}
		}
		return true;
	}

	public bool Contains(ThingDef def)
	{
		return Contains(def, 1);
	}

	public bool Contains(ThingDef def, int minCount)
	{
		int num = 0;
		foreach (Thing content in contents)
		{
			if (content.def == def)
			{
				num += content.stackCount;
			}
			if (num >= minCount)
			{
				return true;
			}
		}
		return false;
	}

	public int NumContained(ThingDef def)
	{
		int num = 0;
		foreach (Thing content in contents)
		{
			if (content.def == def)
			{
				num += content.stackCount;
			}
		}
		return num;
	}

	public void Notify_DestroyingContainedItem(Thing t)
	{
		contents.Remove(t);
	}
}
