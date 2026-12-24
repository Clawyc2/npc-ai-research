using System.Linq;
using Verse;

namespace RimWorld;

public class Alert_NeedColonistBeds : Alert
{
	public override AlertReport Report
	{
		get
		{
			int num = (from bed in Find.ListerBuildings.AllBuildingsColonistOfClass<Building_Bed>()
				where !bed.ForPrisoners && !bed.Medical
				select bed).Count();
			return num < Find.ListerPawns.FreeColonistsCount;
		}
	}

	public Alert_NeedColonistBeds()
	{
		priority = AlertPriority.High;
		baseLabel = "NeedColonistBeds".Translate();
		baseExplanation = "NeedColonistBedsDesc".Translate();
	}
}
