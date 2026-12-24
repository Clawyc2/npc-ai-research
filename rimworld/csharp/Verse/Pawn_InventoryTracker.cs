using System.Linq;

namespace Verse;

public class Pawn_InventoryTracker : Saveable, ThingContainerGiver
{
	protected Pawn pawn;

	public ThingContainer container;

	public Pawn_InventoryTracker(Pawn pawn)
	{
		this.pawn = pawn;
		container = new ThingContainer(this, oneStackOnly: false);
	}

	public ThingContainer GetContainer()
	{
		return container;
	}

	public void ExposeData()
	{
		Scribe_Deep.LookDeep(ref container, "container", this);
	}

	public bool HasAnything()
	{
		return container.Contents.Any();
	}

	public bool TryDrop(Thing thing, out Thing resultingThing)
	{
		return container.TryDrop(thing, pawn.Position, ThingPlaceMode.Near, out resultingThing);
	}

	public bool TryDrop(Thing thing, int count, out Thing resultingThing)
	{
		return container.TryDrop(thing, pawn.Position, ThingPlaceMode.Near, count, out resultingThing);
	}

	public void DropAll(IntVec3 pos)
	{
		while (container.Contents.Any())
		{
			container.TryDrop(container.Contents.First(), pos, ThingPlaceMode.Near, out var _);
		}
	}
}
