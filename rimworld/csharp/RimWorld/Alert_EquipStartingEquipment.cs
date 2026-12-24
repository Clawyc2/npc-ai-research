using Verse;

namespace RimWorld;

public class Alert_EquipStartingEquipment : Alert
{
	public override AlertReport Report
	{
		get
		{
			if (GenDate.DaysPassed > 2)
			{
				return false;
			}
			foreach (Pawn freeColonist in Find.ListerPawns.FreeColonists)
			{
				if (freeColonist.equipment.primary != null)
				{
					return false;
				}
			}
			return AlertReport.Inactive;
		}
	}

	public Alert_EquipStartingEquipment()
	{
		priority = AlertPriority.High;
		baseLabel = "EquipStartingEquipment".Translate();
		baseExplanation = "EquipStartingEquipmentDesc".Translate();
	}
}
