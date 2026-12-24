using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class Pawn_SkillTracker : Saveable
{
	private Pawn pawn;

	public List<SkillRecord> skills = new List<SkillRecord>();

	public Pawn_SkillTracker(Pawn newPawn)
	{
		pawn = newPawn;
		foreach (SkillDef allDef in DefDatabase<SkillDef>.AllDefs)
		{
			skills.Add(new SkillRecord(pawn, allDef));
		}
	}

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref skills, "skills", LookMode.Deep, pawn);
	}

	public SkillRecord GetSkill(SkillDef skillDef)
	{
		for (int i = 0; i < skills.Count; i++)
		{
			if (skills[i].def == skillDef)
			{
				return skills[i];
			}
		}
		Log.Error("Did not find skill of def " + skillDef);
		return null;
	}

	public void SkillsTick()
	{
		if ((Find.TickManager.tickCount + pawn.thingIDNumber) % 200 == 0)
		{
			for (int i = 0; i < skills.Count; i++)
			{
				skills[i].Interval();
			}
		}
	}

	public void Learn(SkillDef sDef, float xp)
	{
		GetSkill(sDef).Learn(xp);
	}

	public float AverageOfRelevantSkillsFor(WorkTypeDef workDef)
	{
		if (workDef.relevantSkills.Count == 0)
		{
			return 3f;
		}
		float num = 0f;
		foreach (SkillDef relevantSkill in workDef.relevantSkills)
		{
			num += (float)GetSkill(relevantSkill).level;
		}
		return num / (float)workDef.relevantSkills.Count;
	}
}
