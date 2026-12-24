using System.Text;
using UnityEngine;

namespace Verse;

public class HitReport
{
	private const float DarknessPenaltyMultiplier = 0.6f;

	public const float ProneMultiplier = 0.2f;

	public const float PronePenaltyMinDistance = 5f;

	public TargetPack target;

	public CoverGiverSet covers;

	public float shotDistance;

	public float hitChanceThroughSkill = 1f;

	public float hitChanceThroughEquipment = 1f;

	public PsychGlow targetLighting = PsychGlow.Lit;

	public float hitChanceThroughTargetSize = 1f;

	public float hitChanceThroughWeather = 1f;

	public float hitChanceThroughSightEfficiency = 1f;

	public float forcedMissRadius = 1f;

	public float HitChanceThroughCover => 1f - covers.overallBlockChance;

	private float HitChanceThroughDarkness
	{
		get
		{
			if (targetLighting == PsychGlow.Dark)
			{
				return 0.6f;
			}
			return 1f;
		}
	}

	public float TotalNonWildShotChance => hitChanceThroughSkill * hitChanceThroughEquipment * hitChanceThroughWeather * HitChanceThroughDarkness * hitChanceThroughTargetSize * hitChanceThroughSightEfficiency;

	public float TotalHitChance
	{
		get
		{
			float value = TotalNonWildShotChance * HitChanceThroughCover;
			return Mathf.Clamp(value, 0.01f, 0.99f);
		}
	}

	public string GetTextReadout()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (forcedMissRadius > 0.3f)
		{
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("WeaponMissRadius".Translate() + "   " + forcedMissRadius.ToString("####0.0"));
		}
		else
		{
			stringBuilder.AppendLine(" " + (int)(TotalHitChance * 100f) + "%");
			stringBuilder.AppendLine("   " + "ShootReportSkill".Translate() + "\t\t" + GenText.AsPercent(hitChanceThroughSkill));
			if (hitChanceThroughEquipment < 0.99f)
			{
				stringBuilder.AppendLine("   " + "ShootReportWeapon".Translate() + "   " + GenText.AsPercent(hitChanceThroughEquipment));
			}
			if (targetLighting == PsychGlow.Dark)
			{
				stringBuilder.AppendLine("   " + "Darkness".Translate() + "       " + GenText.AsPercent(0.6f));
			}
			if (target.HasThing)
			{
				if (target.Thing is Pawn pawn && pawn.Incapacitated && shotDistance > 5f)
				{
					stringBuilder.AppendLine("   " + "TargetProne".Translate() + "      " + GenText.AsPercent(0.2f));
				}
				if (hitChanceThroughTargetSize != 1f)
				{
					stringBuilder.AppendLine("   " + "TargetSize".Translate() + "       " + GenText.AsPercent(hitChanceThroughTargetSize));
				}
			}
			if (hitChanceThroughWeather < 0.99f)
			{
				stringBuilder.AppendLine("   " + "Weather".Translate() + "      " + GenText.AsPercent(hitChanceThroughWeather));
			}
			if (HitChanceThroughCover < 1f)
			{
				stringBuilder.AppendLine("   " + "ShootingCover".Translate() + "\t\t\t\t" + GenText.AsPercent(HitChanceThroughCover));
				foreach (CoverGiver giver in covers.givers)
				{
					stringBuilder.AppendLine("     " + "CoverThingBlocksPercentOfShots".Translate(giver.Thing.Label, GenText.AsPercent(giver.BlockChance)));
				}
			}
			else
			{
				stringBuilder.AppendLine("   (" + "NoCoverLower".Translate() + ")");
			}
		}
		return stringBuilder.ToString();
	}
}
