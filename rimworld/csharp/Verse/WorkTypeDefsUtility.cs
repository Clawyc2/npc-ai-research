using System.Collections.Generic;
using System.Linq;

namespace Verse;

public static class WorkTypeDefsUtility
{
	public static IEnumerable<WorkTypeDef> WorkTypeDefsInPriorityOrder => DefDatabase<WorkTypeDef>.AllDefs.OrderByDescending((WorkTypeDef wt) => wt.naturalPriority);

	public static string LabelTranslated(this WorkTags tags)
	{
		switch (tags)
		{
		case WorkTags.None:
			return "WorkTagNone".Translate();
		case WorkTags.Intellectual:
			return "WorkTagIntellectual".Translate();
		case WorkTags.ManualDumb:
			return "WorkTagManualDumb".Translate();
		case WorkTags.ManualSkilled:
			return "WorkTagManualSkilled".Translate();
		case WorkTags.Violent:
			return "WorkTagViolent".Translate();
		case WorkTags.Caring:
			return "WorkTagCaring".Translate();
		case WorkTags.Social:
			return "WorkTagSocial".Translate();
		case WorkTags.Scary:
			return "WorkTagScary".Translate();
		case WorkTags.Artistic:
			return "WorkTagArtistic".Translate();
		case WorkTags.Crafting:
			return "WorkTagCrafting".Translate();
		case WorkTags.Cooking:
			return "WorkTagCooking".Translate();
		case WorkTags.Firefighting:
			return "WorkTagFirefighting".Translate();
		case WorkTags.Cleaning:
			return "WorkTagCleaning".Translate();
		case WorkTags.Hauling:
			return "WorkTagHauling".Translate();
		case WorkTags.PlantWork:
			return "WorkTagPlantWork".Translate();
		case WorkTags.Mining:
			return "WorkTagMining".Translate();
		default:
			Log.Error("Unknown or mixed worktags for naming: " + (int)tags);
			return "Worktag";
		}
	}
}
