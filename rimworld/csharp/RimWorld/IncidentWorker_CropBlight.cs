using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public class IncidentWorker_CropBlight : IncidentWorker
{
	public override bool TryExecute(IncidentParms parms)
	{
		bool flag = false;
		foreach (Plant item in Find.Map.listerThings.ThingsInGroup(ThingRequestGroup.CultivatedPlant))
		{
			if (item.LifeStage == PlantLifeStage.Growing || item.LifeStage == PlantLifeStage.Mature)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			return false;
		}
		List<Thing> list = Find.Map.listerThings.ThingsInGroup(ThingRequestGroup.CultivatedPlant).ToList();
		for (int num = list.Count - 1; num >= 0; num--)
		{
			((Plant)list[num]).CropBlighted();
		}
		Find.History.AddGameEvent("CropBlight".Translate(), GameEventType.BadNonUrgent, sendLetter: true, string.Empty);
		return true;
	}
}
