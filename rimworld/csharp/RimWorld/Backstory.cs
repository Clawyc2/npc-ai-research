using System.Collections.Generic;
using System.Text;
using Verse;

namespace RimWorld;

public class Backstory
{
	public string defName;

	public string title = "Untitled";

	public string titleShort = "Untitled short";

	public string baseDesc = "No description.";

	public BackstorySlot slot;

	public Dictionary<string, int> skillGains = new Dictionary<string, int>();

	public Dictionary<SkillDef, int> skillGainsResolved = new Dictionary<SkillDef, int>();

	public WorkTags workDisables;

	public List<string> spawnCategories = new List<string>();

	[LoadAlias("bodyNameGlobal")]
	public BodyType bodyTypeGlobal;

	[LoadAlias("bodyNameFemale")]
	public BodyType bodyTypeFemale;

	[LoadAlias("bodyNameMale")]
	public BodyType bodyTypeMale;

	public bool shuffleable = true;

	public IEnumerable<WorkTypeDef> DisabledWorkTypes
	{
		get
		{
			List<WorkTypeDef> list = DefDatabase<WorkTypeDef>.AllDefsListForReading;
			for (int i = 0; i < list.Count; i++)
			{
				if (!AllowsWorkType(list[i]))
				{
					yield return list[i];
				}
			}
		}
	}

	public BodyType BodyTypeFor(Gender g)
	{
		if (bodyTypeGlobal == BodyType.Undefined)
		{
			switch (g)
			{
			case Gender.Sexless:
				break;
			case Gender.Female:
				return bodyTypeFemale;
			default:
				return bodyTypeMale;
			}
		}
		return bodyTypeGlobal;
	}

	public string FullDescriptionFor(Pawn p)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(GenText.TextAdjustedFor(p, baseDesc));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine();
		foreach (SkillDef allDef in DefDatabase<SkillDef>.AllDefs)
		{
			if (skillGainsResolved.ContainsKey(allDef))
			{
				stringBuilder.AppendLine(allDef.skillLabel + ":   " + skillGainsResolved[allDef].ToString("+##;-##"));
			}
		}
		foreach (WorkTypeDef disabledWorkType in DisabledWorkTypes)
		{
			stringBuilder.AppendLine(disabledWorkType.gerundLabel + " " + "DisabledLower".Translate());
		}
		return stringBuilder.ToString();
	}

	public bool AllowsWorkType(WorkTypeDef workDef)
	{
		return (workDisables & workDef.workTags) == 0;
	}

	public void PostLoad()
	{
		defName = GenText.CapitalizedNoSpaces(title + " " + titleShort + " " + baseDesc.GetHashCode());
		if (!title.Equals(GenText.ToNewsCase(title)))
		{
			Log.Warning("Bad capitalization on backstory title: " + title);
			title = GenText.ToNewsCase(title);
		}
		if (slot == BackstorySlot.Adulthood && bodyTypeGlobal == BodyType.Undefined)
		{
			if (bodyTypeMale == BodyType.Undefined)
			{
				Log.Error("Adulthood backstory " + title + " is missing male body type. Defaulting...");
				bodyTypeMale = BodyType.Male;
			}
			if (bodyTypeFemale == BodyType.Undefined)
			{
				Log.Error("Adulthood backstory " + title + " is missing female body type. Defaulting...");
				bodyTypeFemale = BodyType.Female;
			}
		}
	}

	public void ResolveReferences()
	{
		foreach (KeyValuePair<string, int> skillGain in skillGains)
		{
			skillGainsResolved.Add(DefDatabase<SkillDef>.GetNamed(skillGain.Key), skillGain.Value);
		}
		skillGains = null;
	}

	public IEnumerable<string> ConfigErrors()
	{
		if ((workDisables & WorkTags.Violent) != 0 && spawnCategories.Contains("Raider"))
		{
			yield return title + " cannot do Violent work but can spawn as a raider.";
		}
	}

	public override int GetHashCode()
	{
		return defName.GetHashCode();
	}
}
