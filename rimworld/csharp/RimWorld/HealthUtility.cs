using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public static class HealthUtility
{
	public static readonly Color GoodConditionColor = new Color(0.6f, 0.8f, 0.65f);

	public static readonly Color DarkRedColor = new Color(0.73f, 0.02f, 0.02f);

	public static readonly Color ImpairedColor = new Color(0.9f, 0.7f, 0f);

	public static readonly Color SlightlyImpairedColor = new Color(0.9f, 0.9f, 0f);

	public static string GetGeneralConditionLabel(Pawn pawn)
	{
		if (pawn.healthTracker.Health == 0)
		{
			return "Dead".Translate();
		}
		if (pawn.healthTracker.PainShock)
		{
			return "PainShock".Translate();
		}
		if (!pawn.healthTracker.Conscious)
		{
			return "Unconscious".Translate();
		}
		if (pawn.healthTracker.Incapacitated)
		{
			return "Incapacitated".Translate();
		}
		float num = 0f;
		bool flag = true;
		BodyDefPart bodyDefPart = null;
		for (int i = 0; i < pawn.healthTracker.bodyModel.injuries.Count; i++)
		{
			int health = pawn.healthTracker.bodyModel.GetHealth(pawn.healthTracker.bodyModel.injuries[i].Part);
			float num2 = (float)health / (float)pawn.healthTracker.bodyModel.injuries[i].Part.def.GetMaxHealth(pawn);
			if ((num2 < num || flag) && health != 0)
			{
				flag = false;
				num = num2;
				bodyDefPart = pawn.healthTracker.bodyModel.injuries[i].Part;
			}
		}
		if (bodyDefPart == null || Mathf.Approximately(num, 1f))
		{
			if (pawn.healthTracker.bodyModel.Pain > 0.3f)
			{
				return "InPain".Translate();
			}
			return "Healthy".Translate();
		}
		return GetPartConditionLabel(pawn, bodyDefPart).First;
	}

	public static Pair<string, Color> GetPartConditionLabel(Pawn pawn, BodyDefPart part)
	{
		int health = pawn.healthTracker.bodyModel.GetHealth(part);
		float num = (float)health / (float)part.def.GetMaxHealth(pawn);
		string empty = string.Empty;
		Color white = Color.white;
		if (health == 0)
		{
			MissingBodyPart missingBodyPart = (from x in pawn.healthTracker.bodyModel.GetMissingPartsCommonAncestors()
				where x.Part == part
				select x).FirstOrDefault();
			bool flag = false;
			if (missingBodyPart != null && missingBodyPart.IsFresh)
			{
				flag = true;
			}
			if (missingBodyPart == null || missingBodyPart.lastInjury == null || part.depth == BodyPartDepth.Inside)
			{
				empty = ((part == pawn.def.race.body.corePart) ? "SeriouslyImpaired".Translate() : ((part.depth != BodyPartDepth.Inside && !flag) ? "MissingBodyPart".Translate() : ((!part.def.isSolid) ? "DestroyedBodyPart".Translate() : "ShatteredBodyPart".Translate())));
			}
			else
			{
				empty = missingBodyPart.lastInjury.destroyedLabel;
				if (part.def.useDestroyedOutLabel && !missingBodyPart.lastInjury.destroyedOutLabel.NullOrEmpty())
				{
					empty = missingBodyPart.lastInjury.destroyedOutLabel;
				}
				if (flag)
				{
					empty = empty + " (" + "FreshMissingBodyPart".Translate() + ")";
				}
			}
			white = Color.gray;
		}
		else if (num < 0.4f)
		{
			empty = "SeriouslyImpaired".Translate();
			white = DarkRedColor;
		}
		else if (num < 0.7f)
		{
			empty = "Impaired".Translate();
			white = ImpairedColor;
		}
		else if (health < part.def.GetMaxHealth(pawn))
		{
			empty = "SlightlyImpaired".Translate();
			white = SlightlyImpairedColor;
		}
		else
		{
			empty = "GoodCondition".Translate();
			white = GoodConditionColor;
		}
		return new Pair<string, Color>(empty, white);
	}
}
