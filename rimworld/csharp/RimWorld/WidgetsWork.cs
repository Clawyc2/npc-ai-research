using System.Text;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimWorld;

public static class WidgetsWork
{
	public const float WorkBoxSize = 25f;

	private const int MidAptCutoff = 14;

	private static readonly Texture2D WorkBoxBGTex_Bad = ContentFinder<Texture2D>.Get("UI/Widgets/WorkBoxBG_Bad");

	private static readonly Texture2D WorkBoxBGTex_Mid = ContentFinder<Texture2D>.Get("UI/Widgets/WorkBoxBG_Mid");

	private static readonly Texture2D WorkBoxBGTex_Excellent = ContentFinder<Texture2D>.Get("UI/Widgets/WorkBoxBG_Excellent");

	private static readonly Texture2D WorkBoxCheckTex = ContentFinder<Texture2D>.Get("UI/Widgets/WorkBoxCheck");

	private static Color ColorOfPriority(int prio)
	{
		return prio switch
		{
			1 => Color.green, 
			2 => new Color(1f, 0.9f, 0.6f), 
			3 => new Color(0.8f, 0.7f, 0.5f), 
			4 => new Color(0.6f, 0.6f, 0.6f), 
			_ => Color.grey, 
		};
	}

	public static void DrawWorkBoxFor(Vector2 topLeft, Pawn p, WorkTypeDef wType)
	{
		if (p.story.WorkTypeIsDisabled(wType))
		{
			return;
		}
		Rect rect = new Rect(topLeft.x, topLeft.y, 25f, 25f);
		DrawAdjustedBackground(rect, p, wType);
		if (Find.PlaySettings.useWorkPriorities)
		{
			int priority = p.workSettings.GetPriority(wType);
			string label = ((priority <= 0) ? string.Empty : priority.ToString());
			Text.Alignment = TextAnchor.MiddleCenter;
			GUI.color = ColorOfPriority(priority);
			Rect innerRect = rect.GetInnerRect(-3f);
			innerRect.y += 4f;
			innerRect.x -= 2f;
			Widgets.Label(innerRect, label);
			GUI.color = Color.white;
			Text.Alignment = TextAnchor.UpperLeft;
			if (Event.current.type != 0 || !rect.Contains(Event.current.mousePosition))
			{
				return;
			}
			if (Event.current.button == 0)
			{
				int num = p.workSettings.GetPriority(wType) - 1;
				if (num < 0)
				{
					num = 4;
				}
				p.workSettings.SetPriority(wType, num);
				SoundDefOf.TickHigh.PlayOneShotOnCamera();
			}
			if (Event.current.button == 1)
			{
				int num2 = p.workSettings.GetPriority(wType) + 1;
				if (num2 > 4)
				{
					num2 = 0;
				}
				p.workSettings.SetPriority(wType, num2);
				SoundDefOf.TickLow.PlayOneShotOnCamera();
			}
			Event.current.Use();
			return;
		}
		int priority2 = p.workSettings.GetPriority(wType);
		if (priority2 > 0)
		{
			GUI.DrawTexture(rect, WorkBoxCheckTex);
		}
		if (Widgets.InvisibleButton(rect))
		{
			if (p.workSettings.GetPriority(wType) > 0)
			{
				p.workSettings.SetPriority(wType, 0);
				SoundDefOf.TickLow.PlayOneShotOnCamera();
			}
			else
			{
				p.workSettings.SetPriority(wType, 4);
				SoundDefOf.TickHigh.PlayOneShotOnCamera();
			}
		}
	}

	public static TipSignal TipForPawnWorker(Pawn p, WorkTypeDef wDef)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(wDef.gerundLabel);
		if (p.story.WorkTypeIsDisabled(wDef))
		{
			stringBuilder.Append("CannotDoThisWork".Translate(p.Nickname));
		}
		else
		{
			string text = string.Empty;
			if (wDef.relevantSkills.Count == 0)
			{
				text = "NoneBrackets".Translate();
			}
			else
			{
				foreach (SkillDef relevantSkill in wDef.relevantSkills)
				{
					text = text + relevantSkill.skillLabel + ", ";
				}
				text = text.Substring(0, text.Length - 2);
			}
			stringBuilder.AppendLine("RelevantSkills".Translate(text, p.skills.AverageOfRelevantSkillsFor(wDef).ToString(), 20));
			stringBuilder.AppendLine();
			stringBuilder.Append(wDef.tooltipDesc);
		}
		return stringBuilder.ToString();
	}

	private static void DrawAdjustedBackground(Rect boxRect, Pawn p, WorkTypeDef workDef)
	{
		float num = p.skills.AverageOfRelevantSkillsFor(workDef);
		Texture2D image;
		Texture2D image2;
		float a;
		if (num <= 14f)
		{
			image = WorkBoxBGTex_Bad;
			image2 = WorkBoxBGTex_Mid;
			a = num / 14f;
		}
		else
		{
			image = WorkBoxBGTex_Mid;
			image2 = WorkBoxBGTex_Excellent;
			a = (num - 14f) / 6f;
		}
		GUI.DrawTexture(boxRect, image);
		GUI.color = new Color(1f, 1f, 1f, a);
		GUI.DrawTexture(boxRect, image2);
		GUI.color = Color.white;
	}
}
