using RimWorld;

namespace Verse.AI;

public class ThingReservation : Saveable
{
	public Pawn reserver;

	public ReservationType type;

	public TargetPack target;

	public Faction Faction => reserver.Faction;

	public ThingReservation()
	{
	}

	public ThingReservation(Pawn claimant, ReservationType interaction, TargetPack target)
	{
		reserver = claimant;
		type = interaction;
		this.target = target;
	}

	public void ExposeData()
	{
		Scribe_References.LookReference(ref reserver, "pawn");
		Scribe_Values.LookValue(ref type, "resType", ReservationType.Total, forceSave: true);
		Scribe_TargetPack.LookTargetPack(ref target, "target");
	}
}
