using Verse;

namespace RimWorld;

public class Pawn_Ownership : Saveable
{
	private Pawn pawn;

	public Building_Bed ownedBed { get; private set; }

	public Room OwnedPrivateRoom
	{
		get
		{
			if (ownedBed == null)
			{
				return null;
			}
			Room room = RoomQuery.RoomAt(ownedBed.Position);
			if (room == null)
			{
				return null;
			}
			if (room.RoomOwner == pawn)
			{
				return room;
			}
			return null;
		}
	}

	public Pawn_Ownership(Pawn pawn)
	{
		this.pawn = pawn;
	}

	public void ExposeData()
	{
		Building_Bed refee = ownedBed;
		Scribe_References.LookReference(ref refee, "ownedBed");
		ownedBed = refee;
		if (Scribe.mode == LoadSaveMode.PostLoadInit && ownedBed != null)
		{
			ownedBed.owner = pawn;
		}
	}

	public void ClaimBed(Building_Bed newBed)
	{
		UnclaimBed();
		if (newBed.owner != null)
		{
			newBed.owner.ownership.UnclaimBed();
		}
		newBed.owner = pawn;
		ownedBed = newBed;
		if (newBed.Medical)
		{
			Log.Warning(pawn.Label + " claimed medical bed.");
			UnclaimBed();
		}
	}

	public void UnclaimBed()
	{
		if (ownedBed != null)
		{
			ownedBed.owner = null;
			ownedBed = null;
		}
	}

	public void UnclaimAll()
	{
		UnclaimBed();
	}

	public void Notify_ChangedJailer()
	{
		if (ownedBed != null && ((ownedBed.ForPrisoners && pawn.JailerFaction == null) || (!ownedBed.ForPrisoners && pawn.JailerFaction != null)))
		{
			UnclaimBed();
		}
	}
}
