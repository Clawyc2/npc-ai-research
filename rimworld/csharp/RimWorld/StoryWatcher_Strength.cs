using Verse;

namespace RimWorld;

public class StoryWatcher_Strength
{
	public float StrengthRating
	{
		get
		{
			float num = 0f;
			foreach (Pawn freeColonist in Find.ListerPawns.FreeColonists)
			{
				num = (freeColonist.Incapacitated ? (num + 0.4f) : (num + 1f));
			}
			foreach (Building allBuildingsColonistCombatTarget in Find.ListerBuildings.allBuildingsColonistCombatTargets)
			{
				if (allBuildingsColonistCombatTarget.def.eType == EntityType.Building_Turret)
				{
					num += 0.4f;
				}
			}
			return num;
		}
	}
}
