using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public class Pawn_WorkSettings : Saveable
{
	public const int LowestPriority = 4;

	private const int MaxInitialActiveWorks = 6;

	private Pawn pawn;

	private Dictionary<WorkTypeDef, int> workPriorities = new Dictionary<WorkTypeDef, int>();

	public IEnumerable<WorkTypeDef> ActiveWorkTypesByPriority
	{
		get
		{
			if (Find.PlaySettings.useWorkPriorities)
			{
				return from kvp in workPriorities
					where kvp.Value > 0
					orderby kvp.Value, -kvp.Key.naturalPriority
					select kvp.Key;
			}
			return from kvp in workPriorities
				where kvp.Value > 0
				orderby -kvp.Key.naturalPriority
				select kvp.Key;
		}
	}

	public Pawn_WorkSettings()
	{
	}

	public Pawn_WorkSettings(Pawn pawn)
	{
		this.pawn = pawn;
	}

	public void ExposeData()
	{
		Scribe_Collections.LookDictionary(ref workPriorities, "workPriorities");
	}

	public void InitialSetupFromSkills()
	{
		workPriorities.Clear();
		int num = 0;
		foreach (WorkTypeDef item in from w in DefDatabase<WorkTypeDef>.AllDefs
			where !w.alwaysStartActive && !pawn.story.WorkTypeIsDisabled(w)
			orderby pawn.skills.AverageOfRelevantSkillsFor(w) descending
			select w)
		{
			if (num >= 6)
			{
				break;
			}
			SetPriority(item, 4);
			num++;
		}
		foreach (WorkTypeDef item2 in DefDatabase<WorkTypeDef>.AllDefs.Where((WorkTypeDef w) => w.alwaysStartActive))
		{
			if (!pawn.story.WorkTypeIsDisabled(item2))
			{
				SetPriority(item2, 4);
			}
		}
	}

	public void ApplyWorkDisables()
	{
		foreach (WorkTypeDef disabledWorkType in pawn.story.DisabledWorkTypes)
		{
			Disable(disabledWorkType);
		}
	}

	public void SetPriority(WorkTypeDef w, int priority)
	{
		if (priority != 0 && pawn.story.WorkTypeIsDisabled(w))
		{
			Log.Error(string.Concat("Tried to change priority on disabled worktype ", w, " for pawn ", pawn));
			return;
		}
		if (priority < 0 || priority > 4)
		{
			Log.Message("Trying to set work to invalid priority " + priority);
		}
		workPriorities[w] = priority;
		if (priority == 0)
		{
			pawn.MindState.Notify_WorkPriorityDisabled(w);
		}
	}

	public int GetPriority(WorkTypeDef w)
	{
		if (!workPriorities.ContainsKey(w))
		{
			return 0;
		}
		int num = workPriorities[w];
		if (num > 0 && !Find.PlaySettings.useWorkPriorities)
		{
			return 1;
		}
		return num;
	}

	public bool WorkIsActive(WorkTypeDef w)
	{
		return GetPriority(w) > 0;
	}

	public void Disable(WorkTypeDef w)
	{
		SetPriority(w, 0);
	}

	public void DisableAll()
	{
		foreach (WorkTypeDef allDef in DefDatabase<WorkTypeDef>.AllDefs)
		{
			Disable(allDef);
		}
	}
}
