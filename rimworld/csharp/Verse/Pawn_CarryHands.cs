using RimWorld;
using Verse.Sound;

namespace Verse;

public class Pawn_CarryHands : Saveable, ThingContainerGiver
{
	public Pawn pawn;

	public ThingContainer container;

	public Thing CarriedThing => container.OnlyOrNull();

	public Pawn_CarryHands(Pawn pawn)
	{
		this.pawn = pawn;
		container = new ThingContainer(this, oneStackOnly: true);
	}

	public void ExposeData()
	{
		Scribe_Deep.LookDeep(ref container, "container", this);
	}

	public ThingContainer GetContainer()
	{
		return container;
	}

	public void NotifyStorage(Thing item)
	{
		Building_Storage building_Storage = null;
		if (item.StoringBuilding() != null)
		{
			building_Storage = item.StoringBuilding() as Building_Storage;
		}
		building_Storage?.Notify_LostThing(item);
	}

	public bool TryStartCarry(Thing item)
	{
		NotifyStorage(item);
		if (container.TryAdd(item))
		{
			item.def.soundPickup.PlayOneShot(item.Position);
			return true;
		}
		return false;
	}

	public bool TryStartCarry(Thing item, int count)
	{
		NotifyStorage(item);
		if (container.TryAdd(item, count))
		{
			item.def.soundPickup.PlayOneShot(item.Position);
			return true;
		}
		return false;
	}

	public bool TryDropCarriedThing(IntVec3 dropLoc, ThingPlaceMode mode, out Thing resultingThing)
	{
		if (container.TryDrop(CarriedThing, dropLoc, mode, out resultingThing))
		{
			if (pawn.Faction.IsHostileToward(Faction.OfColony))
			{
				resultingThing.SetForbidden(value: true, warnOnFail: false);
			}
			return true;
		}
		return false;
	}

	public bool TryDropCarriedThing(IntVec3 dropLoc, int count, ThingPlaceMode mode, out Thing resultingThing)
	{
		if (container.TryDrop(CarriedThing, dropLoc, mode, count, out resultingThing))
		{
			if (pawn.Faction.IsHostileToward(Faction.OfColony))
			{
				resultingThing.SetForbidden(value: true, warnOnFail: false);
			}
			return true;
		}
		return false;
	}

	public void CarryHandsTick()
	{
		container.ThingContainerTick();
	}
}
