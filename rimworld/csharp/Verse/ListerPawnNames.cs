using System.Collections.Generic;
using System.Linq;
using RimWorld;

namespace Verse;

public static class ListerPawnNames
{
	public static IEnumerable<PawnName> AllPawnsNamesEverUsed
	{
		get
		{
			foreach (Pawn p3 in MapInitData.colonists)
			{
				yield return p3.story.name;
			}
			if (Game.Mode == GameMode.OnMap && Find.Map != null && Map.Initialized)
			{
				foreach (Pawn p2 in Find.ListerPawns.AllPawns)
				{
					if (p2.story != null)
					{
						yield return p2.story.name;
					}
				}
				foreach (Corpse corpse in Find.ListerThings.ThingsInGroup(ThingRequestGroup.Corpse).Cast<Corpse>())
				{
					if (corpse.sourcePawn.story != null)
					{
						yield return corpse.sourcePawn.story.name;
					}
				}
			}
			foreach (Pawn p in PawnGroupMaker.MakingPawns)
			{
				if (p.story != null)
				{
					yield return p.story.name;
				}
			}
		}
	}
}
