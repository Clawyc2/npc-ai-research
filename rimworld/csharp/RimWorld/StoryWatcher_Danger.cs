using System.Linq;
using RimWorld.SquadAI;
using UnityEngine;
using Verse;

namespace RimWorld;

public class StoryWatcher_Danger
{
	private const int UpdateInterval = 101;

	private const int ColonistHarmedDangerSeconds = 15;

	private StoryDanger dangerRatingInt;

	private int lastUpdateTick = -10000;

	private int lastColonistHarmedTick = -10000;

	public StoryDanger DangerRating
	{
		get
		{
			if (Find.TickManager.tickCount > lastUpdateTick + 101)
			{
				int num = Find.ListerPawns.PawnsHostileToColony.Count();
				if (num == 0)
				{
					dangerRatingInt = StoryDanger.None;
				}
				else if (num <= Mathf.CeilToInt((float)Find.ListerPawns.FreeColonistsCount * 0.5f))
				{
					dangerRatingInt = StoryDanger.Low;
				}
				else
				{
					dangerRatingInt = StoryDanger.Low;
					if (lastColonistHarmedTick > Find.TickManager.tickCount - 900)
					{
						dangerRatingInt = StoryDanger.High;
					}
					else
					{
						foreach (Brain allSquadBrain in Find.SquadBrianManager.allSquadBrains)
						{
							if (allSquadBrain.curState is State_AssaultColony)
							{
								dangerRatingInt = StoryDanger.High;
								break;
							}
						}
					}
				}
				lastUpdateTick = Find.TickManager.tickCount;
			}
			return dangerRatingInt;
		}
	}

	public void Notify_ColonistHarmedExternally()
	{
		lastColonistHarmedTick = Find.TickManager.tickCount;
	}
}
