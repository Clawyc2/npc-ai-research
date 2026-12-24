using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Verse;

public class ConceptTracker : Saveable
{
	private const float GameStartGracePeriod = 8f;

	private const float KnowledgeDecayRate = 0.015f;

	private const float LessonNeedDecayRate = 0.4f;

	private const float OpportunityMaxDesireAdd = 60f;

	public const float KnowledgeForAutoNoteVanish = 20f;

	private const int NewNoteCheckInterval = 15;

	private const float MaxLessonInterval = 160f;

	private Dictionary<ConceptDef, float> opportunities = new Dictionary<ConceptDef, float>();

	private float timeSinceLesson = 5f;

	private float RelaxDesire => 100f - timeSinceLesson * 0.625f;

	private TutorNote ActiveNote => Find.TutorNoteManager.activeNote;

	public string DebugString
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("RelaxDesire: " + RelaxDesire);
			foreach (ConceptDef item in DefDatabase<ConceptDef>.AllDefs.OrderByDescending((ConceptDef co) => LessonDesire(co)))
			{
				if (KnowledgeDatabase.IsLockedComplete(item))
				{
					stringBuilder.AppendLine(item.defName + " complete");
					continue;
				}
				stringBuilder.AppendLine(item.defName + "\n   know " + KnowledgeDatabase.GetKnowledge(item).ToString("######0.000") + "\n   need " + opportunities[item].ToString("######0.000") + "\n   des " + LessonDesire(item).ToString("#####0.000"));
			}
			return stringBuilder.ToString();
		}
	}

	public void ExposeData()
	{
		Scribe_Collections.LookDictionary(ref opportunities, "opportunities", LookMode.DefReference, LookMode.Value);
	}

	private float OpportunityOf(ConceptDef conc)
	{
		if (opportunities.TryGetValue(conc, out var value))
		{
			return value;
		}
		opportunities[conc] = 0f;
		return 0f;
	}

	public void TeachOpportunity(ConceptDef conc, OpportunityType opp)
	{
		TeachOpportunity(conc, null, opp);
	}

	public void TeachOpportunity(ConceptDef conc, Thing subject, OpportunityType opp)
	{
		float value = 999f;
		switch (opp)
		{
		case OpportunityType.GuiFrame:
			value = 0.2f;
			break;
		case OpportunityType.Low:
			value = 25f;
			break;
		case OpportunityType.GoodToKnow:
			value = 40f;
			break;
		case OpportunityType.Important:
			value = 75f;
			break;
		case OpportunityType.Critical:
			value = 100f;
			break;
		default:
			Log.Error("Unknown need");
			break;
		}
		opportunities[conc] = value;
	}

	public void Notify_KnowledgeDemonstrated(ConceptDef conc)
	{
		if (KnowledgeDatabase.IsLockedComplete(conc))
		{
			opportunities[conc] = 0f;
		}
		if (ActiveNote != null && ActiveNote.concept == conc && KnowledgeDatabase.GetKnowledge(conc) > 20f)
		{
			ActiveNote.InitiateExpiry();
		}
	}

	public void ConceptTrackerUpdate()
	{
		if (Time.timeSinceLevelLoad < 8f || !Prefs.AdaptiveTrainingEnabled || Find.TickManager.NotPlaying)
		{
			return;
		}
		if (Find.TutorNoteManager.activeNote != null)
		{
			timeSinceLesson = 0f;
		}
		else
		{
			timeSinceLesson += Time.deltaTime;
		}
		foreach (ConceptDef allDef in DefDatabase<ConceptDef>.AllDefs)
		{
			if (KnowledgeDatabase.IsLockedComplete(allDef))
			{
				continue;
			}
			float knowledge = KnowledgeDatabase.GetKnowledge(allDef);
			knowledge -= 0.015f * Time.deltaTime;
			if (knowledge < 0f)
			{
				knowledge = 0f;
			}
			KnowledgeDatabase.SetKnowledge(allDef, knowledge);
			if (allDef.opportunityDecays)
			{
				float num = OpportunityOf(allDef);
				num -= 0.4f * Time.deltaTime;
				if (num < 0f)
				{
					num = 0f;
				}
				opportunities[allDef] = num;
			}
		}
		if (Time.frameCount % 15 != 0 || Find.TutorNoteManager.activeNote != null)
		{
			return;
		}
		ConceptDef conceptDef = MostWantedDef();
		if (conceptDef != null)
		{
			float num2 = LessonDesire(conceptDef);
			if (num2 > 0.1f && RelaxDesire < num2)
			{
				InitiateLesson(conceptDef);
			}
		}
	}

	private ConceptDef MostWantedDef()
	{
		float num = -9999f;
		ConceptDef result = null;
		foreach (ConceptDef allDef in DefDatabase<ConceptDef>.AllDefs)
		{
			float num2 = LessonDesire(allDef);
			if (num2 > num && (!allDef.needsOpportunity || !(OpportunityOf(allDef) < 0.1f)) && !(KnowledgeDatabase.GetKnowledge(allDef) > 15f))
			{
				num = num2;
				result = allDef;
			}
		}
		return result;
	}

	private float LessonDesire(ConceptDef conc)
	{
		if (KnowledgeDatabase.IsLockedComplete(conc))
		{
			return 0f;
		}
		if (conc.needsOpportunity && OpportunityOf(conc) < 0.1f)
		{
			return 0f;
		}
		float num = 0f;
		num += (float)conc.priority;
		num += OpportunityOf(conc) / 100f * 60f;
		return num * (1f - KnowledgeDatabase.GetKnowledge(conc) / 100f);
	}

	private void InitiateLesson(ConceptDef def)
	{
		Find.TutorNoteManager.StartShow(new TutorNote(def));
	}

	public void ForceTrainingItem()
	{
		InitiateLesson(DefDatabase<ConceptDef>.AllDefs.OrderByDescending((ConceptDef def) => LessonDesire(def)).First());
	}
}
