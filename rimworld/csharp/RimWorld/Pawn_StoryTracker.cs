using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Pawn_StoryTracker : Saveable
{
	private const int BaseSkillLevel = 3;

	private const float PassionChancePerLevel = 0.11f;

	private const float PassionMajorChance = 0.2f;

	private Pawn pawn;

	public PawnName name = new PawnName();

	public Backstory childhood;

	public Backstory adulthood;

	public Color skinColor = Color.white;

	public Color hairColor = Color.white;

	public CrownType crownType;

	public string headGraphicPath = string.Empty;

	public HairDef hairDef;

	public TraitSet traits;

	public BodyType BodyType => adulthood.BodyTypeFor(pawn.gender);

	public IEnumerable<Backstory> AllStoryItems
	{
		get
		{
			yield return childhood;
			yield return adulthood;
		}
	}

	public IEnumerable<WorkTypeDef> DisabledWorkTypes
	{
		get
		{
			foreach (Backstory item in AllStoryItems)
			{
				if (item == null)
				{
					continue;
				}
				foreach (WorkTypeDef disabledWorkType in item.DisabledWorkTypes)
				{
					yield return disabledWorkType;
				}
			}
		}
	}

	public WorkTags CombinedDisabledWorkTags
	{
		get
		{
			WorkTags workTags = WorkTags.None;
			foreach (Backstory allStoryItem in AllStoryItems)
			{
				if (allStoryItem != null)
				{
					workTags |= allStoryItem.workDisables;
				}
			}
			return workTags;
		}
	}

	public IEnumerable<WorkTags> DisabledWorkTags
	{
		get
		{
			WorkTags disabledTags = CombinedDisabledWorkTags;
			foreach (WorkTags workTag in disabledTags.GetAllSelectedItems<WorkTags>())
			{
				if (workTag != 0)
				{
					yield return workTag;
				}
			}
		}
	}

	public int NumStorySlots => Enum.GetValues(typeof(BackstorySlot)).Length;

	public Pawn_StoryTracker(Pawn pawn)
	{
		this.pawn = pawn;
		traits = new TraitSet(pawn);
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref name.first, "name.first");
		Scribe_Values.LookValue(ref name.last, "name.last");
		Scribe_Values.LookValue(ref name.nick, "name.nick");
		string value = ((childhood == null) ? null : childhood.defName);
		Scribe_Values.LookValue(ref value, "childhood");
		childhood = BackstoryDatabase.GetNamed(value);
		string value2 = ((adulthood == null) ? null : adulthood.defName);
		Scribe_Values.LookValue(ref value2, "adulthood");
		adulthood = BackstoryDatabase.GetNamed(value2);
		Scribe_Values.LookValue(ref skinColor, "skinColor");
		Scribe_Values.LookValue(ref hairColor, "hairColor");
		Scribe_Values.LookValue(ref crownType, "crownType", CrownType.Undefined);
		Scribe_Values.LookValue(ref headGraphicPath, "headGraphicPath");
		Scribe_Defs.LookDef(ref hairDef, "hairDef");
		Scribe_Deep.LookDeep(ref traits, "traits", pawn);
	}

	public bool WorkTypeIsDisabled(WorkTypeDef w)
	{
		return DisabledWorkTypes.Contains(w);
	}

	public bool WorkTagIsDisabled(WorkTags w)
	{
		return (CombinedDisabledWorkTags & w) != 0;
	}

	public Backstory GetBackstory(BackstorySlot slot)
	{
		if (slot == BackstorySlot.Childhood)
		{
			return childhood;
		}
		return adulthood;
	}

	public void MakeSkillsFromBackstory()
	{
		foreach (SkillDef allDef in DefDatabase<SkillDef>.AllDefs)
		{
			int num = FinalLevelOfSkill(allDef);
			SkillRecord skill = pawn.skills.GetSkill(allDef);
			skill.level = num;
			if (skill.TotallyDisabled)
			{
				continue;
			}
			float num2 = (float)num * 0.11f;
			float value = Rand.Value;
			if (value < num2)
			{
				if (value < num2 * 0.2f)
				{
					skill.passion = Passion.Major;
				}
				else
				{
					skill.passion = Passion.Minor;
				}
			}
			skill.xpSinceLastLevel = Rand.Range(skill.XpRequiredForLevelUp * 0.1f, skill.XpRequiredForLevelUp * 0.9f);
		}
	}

	private int FinalLevelOfSkill(SkillDef sDef)
	{
		int num = 3;
		foreach (Backstory item in AllStoryItems.Where((Backstory item) => item != null))
		{
			foreach (KeyValuePair<SkillDef, int> item2 in item.skillGainsResolved)
			{
				if (item2.Key == sDef)
				{
					num += item2.Value;
				}
			}
		}
		if (num < 0)
		{
			num = 0;
		}
		if (num > 20)
		{
			num = 20;
		}
		return num;
	}
}
