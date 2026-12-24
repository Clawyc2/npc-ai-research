using Verse;

namespace RimWorld;

public class Alert_EquipStartingWeapons : Alert
{
	public override AlertReport Report
	{
		get
		{
			if (GenDate.DaysPassed > 5)
			{
				return false;
			}
			foreach (Pawn freeColonist in Find.ListerPawns.FreeColonists)
			{
				if (freeColonist.equipment.primary == null)
				{
					return true;
				}
			}
			return false;
		}
	}

	public Alert_EquipStartingWeapons()
	{
		priority = AlertPriority.High;
		baseLabel = "AlertEquipStartingWeapons".Translate();
		baseExplanation = "AlertEquipStartingWeaponsDesc".Translate();
	}
}
