using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class PassingShipManager : Saveable
{
	public List<PassingShip> passingShips = new List<PassingShip>();

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref passingShips, "passingShips", LookMode.Deep);
	}

	public void AddVisitor(PassingShip vis)
	{
		passingShips.Add(vis);
	}

	public void VisitorDeparts(PassingShip vis)
	{
		passingShips.Remove(vis);
	}

	public void VisitorManagerTick()
	{
		for (int num = passingShips.Count - 1; num >= 0; num--)
		{
			passingShips[num].VisitorTick();
		}
	}
}
