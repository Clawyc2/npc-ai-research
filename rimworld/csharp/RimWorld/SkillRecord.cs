using System.Text;
using Verse;

namespace RimWorld;

public class SkillRecord : Saveable
{
	public const int IntervalTicks = 200;

	public const int MinLevel = 0;

	public const int MaxLevel = 20;

	private Pawn pawn;

	public SkillDef def;

	public int level;

	public Passion passion;

	public float xpSinceLastLevel;

	public float XpRequiredForLevelUp => XpRequiredToLevelUpFrom(level);

	public float XpProgressPercent => xpSinceLastLevel / XpRequiredForLevelUp;

	public float XpTotalEarned
	{
		get
		{
			float num = 0f;
			for (int i = 0; i < level; i++)
			{
				num += XpRequiredToLevelUpFrom(i);
			}
			return num;
		}
	}

	public bool TotallyDisabled
	{
		get
		{
			foreach (WorkTypeDef allDef in DefDatabase<WorkTypeDef>.AllDefs)
			{
				foreach (SkillDef relevantSkill in allDef.relevantSkills)
				{
					if (relevantSkill == def && !pawn.story.WorkTypeIsDisabled(allDef))
					{
						return false;
					}
				}
			}
			return true;
		}
	}

	private string LevelDescriptor => level switch
	{
		0 => "Skill0".Translate(), 
		1 => "Skill1".Translate(), 
		2 => "Skill2".Translate(), 
		3 => "Skill3".Translate(), 
		4 => "Skill4".Translate(), 
		5 => "Skill5".Translate(), 
		6 => "Skill6".Translate(), 
		7 => "Skill7".Translate(), 
		8 => "Skill8".Translate(), 
		9 => "Skill9".Translate(), 
		10 => "Skill10".Translate(), 
		11 => "Skill11".Translate(), 
		12 => "Skill12".Translate(), 
		13 => "Skill13".Translate(), 
		14 => "Skill14".Translate(), 
		15 => "Skill15".Translate(), 
		16 => "Skill16".Translate(), 
		17 => "Skill17".Translate(), 
		18 => "Skill18".Translate(), 
		19 => "Skill19".Translate(), 
		20 => "Skill20".Translate(), 
		_ => "Unknown", 
	};

	public SkillRecord()
	{
	}

	public SkillRecord(Pawn pawn)
	{
		this.pawn = pawn;
	}

	public SkillRecord(Pawn pawn, SkillDef def)
	{
		this.pawn = pawn;
		this.def = def;
	}

	public void ExposeData()
	{
		Scribe_Defs.LookDef(ref def, "def");
		Scribe_Values.LookValue(ref level, "level", 0);
		Scribe_Values.LookValue(ref xpSinceLastLevel, "xpSinceLastLevel", 0f);
		Scribe_Values.LookValue(ref passion, "passion", Passion.None);
	}

	public void Interval()
	{
		switch (level)
		{
		case 10:
			Learn(-0.25f);
			break;
		case 11:
			Learn(-0.5f);
			break;
		case 12:
			Learn(-1f);
			break;
		case 13:
			Learn(-2f);
			break;
		case 14:
			Learn(-3f);
			break;
		case 15:
			Learn(-4f);
			break;
		case 16:
			Learn(-6f);
			break;
		case 17:
			Learn(-8f);
			break;
		case 18:
			Learn(-10f);
			break;
		case 19:
			Learn(-15f);
			break;
		case 20:
			Learn(-20f);
			break;
		}
	}

	public float XpRequiredToLevelUpFrom(int startingLevel)
	{
		return 1000 + startingLevel * 1000;
	}

	public void Learn(float xp)
	{
		if (xp < 0f && level == 0)
		{
			return;
		}
		if (xp > 0f)
		{
			if (passion == Passion.None)
			{
				xp *= 0.3333f;
			}
			else if (passion == Passion.Major)
			{
				xp *= 1.5f;
			}
			if (DebugSettings.fastLearning)
			{
				xp *= 200f;
			}
		}
		xpSinceLastLevel += xp;
		if (level >= 20 && xpSinceLastLevel > XpRequiredForLevelUp - 1f)
		{
			xpSinceLastLevel = XpRequiredForLevelUp - 1f;
		}
		while (xpSinceLastLevel >= XpRequiredForLevelUp)
		{
			xpSinceLastLevel -= XpRequiredForLevelUp;
			level++;
			if (level >= 20)
			{
				level = 20;
				xpSinceLastLevel = 0f;
				break;
			}
		}
		while (xpSinceLastLevel < 0f)
		{
			level--;
			xpSinceLastLevel += XpRequiredForLevelUp;
			if (level <= 0)
			{
				level = 0;
				xpSinceLastLevel = 0f;
				break;
			}
		}
	}

	public TipSignal GetTooltip()
	{
		return new TipSignal(GetSkillDescription, def.GetHashCode() * 397945);
	}

	private string GetSkillDescription()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Level".Translate() + " " + level + ": " + LevelDescriptor);
		if (Game.Mode == GameMode.OnMap)
		{
			stringBuilder.AppendLine("ProgressToNextLevel".Translate() + ": " + xpSinceLastLevel.ToString("########0") + " / " + XpRequiredForLevelUp);
		}
		stringBuilder.Append("Passion".Translate() + ": ");
		switch (passion)
		{
		case Passion.None:
			stringBuilder.Append("PassionNone".Translate("0.3"));
			break;
		case Passion.Minor:
			stringBuilder.Append("PassionMinor".Translate("1.0"));
			break;
		case Passion.Major:
			stringBuilder.Append("PassionMajor".Translate("1.5"));
			break;
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("EffectsAtLevel".Translate(level) + ":");
		bool flag = false;
		foreach (SkillNeedDef allDef in DefDatabase<SkillNeedDef>.AllDefs)
		{
			if (allDef.skill == def)
			{
				flag = true;
				float num = allDef.FactorFor(pawn);
				if (allDef.reportInverse)
				{
					num = 1f - num;
				}
				stringBuilder.AppendLine("- " + string.Format(allDef.description, (num * 100f).ToString("###0.0")));
			}
		}
		if (!flag)
		{
			stringBuilder.Append("This skill does nothing in this unfinished version of RimWorld.");
		}
		return stringBuilder.ToString().TrimEnd('\n');
	}
}
