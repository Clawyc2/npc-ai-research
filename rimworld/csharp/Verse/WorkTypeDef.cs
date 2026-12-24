using System.Collections.Generic;
using RimWorld;

namespace Verse;

public class WorkTypeDef : Def
{
	public WorkTags workTags;

	public string pawnLabel;

	public string gerundLabel;

	public string verb;

	public string tooltipDesc = "Work needs tooltip.";

	public int naturalPriority;

	public bool alwaysStartActive;

	public List<SkillDef> relevantSkills = new List<SkillDef>();

	public bool emergency;

	[Unsaved]
	public bool mixedEmergency;

	public override void ResolveReferences()
	{
		if (!emergency)
		{
			return;
		}
		foreach (WorkGiverDef allDef in DefDatabase<WorkGiverDef>.AllDefs)
		{
			if (allDef.forceNoEmergency)
			{
				mixedEmergency = true;
				break;
			}
		}
	}
}
