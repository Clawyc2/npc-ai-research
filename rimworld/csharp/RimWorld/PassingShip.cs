using System;
using Verse;

namespace RimWorld;

public class PassingShip : ICommunicable, LoadReferenceable, Saveable
{
	public string name = "Nameless";

	public int ticksUntilDeparture = 40000;

	public virtual string FullTitle => "ErrorFullTitle";

	public bool Departed => ticksUntilDeparture <= 0;

	public virtual void ExposeData()
	{
		Scribe_Values.LookValue(ref name, "name");
		Scribe_Values.LookValue(ref ticksUntilDeparture, "ticksUntilDeparture", 0);
	}

	public void VisitorTick()
	{
		ticksUntilDeparture--;
		if (ticksUntilDeparture <= 0)
		{
			Depart();
		}
	}

	protected virtual void Depart()
	{
		if (Find.ListerBuildings.ColonistsHaveBuilding(ThingDefOf.CommsConsole))
		{
			Messages.Message("MessageShipHasLeftCommsRange".Translate(FullTitle));
		}
		Find.VisitorManager.VisitorDeparts(this);
	}

	public virtual void TryOpenComms(Pawn negotiator)
	{
		throw new NotImplementedException();
	}

	public string GetLabel()
	{
		return name;
	}

	public string GetInfoText()
	{
		return FullTitle;
	}

	public string GetUniqueLoadID()
	{
		return name;
	}
}
