using System.Linq;
using Verse;

namespace RimWorld;

public class ColonyInfo : Saveable
{
	private string colonyName = string.Empty;

	public bool ColonyHasName => colonyName != string.Empty;

	public string ColonyName
	{
		get
		{
			if (!ColonyHasName)
			{
				return "Colony".Translate();
			}
			return colonyName;
		}
		set
		{
			colonyName = value;
		}
	}

	public void ColonyInfoTick()
	{
		if (!ColonyHasName && Find.TickManager.tickCount % 1000 == 0 && GenDate.DaysPassed > 5 && Find.ListerPawns.FreeColonistsCount >= 3 && !Find.GameEnder.gameEnding && !Find.ListerPawns.PawnsHostileToColony.Any())
		{
			Find.LayerStack.Add(new Dialog_NameColony());
		}
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref colonyName, "colonyName");
	}
}
