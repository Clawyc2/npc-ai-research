using System.Text;
using RimWorld;

namespace Verse;

public class Verb_Shoot : Verb_LaunchProjectile
{
	public override string InfoTextFull
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(verbProps.description);
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.Append("Damage: " + verbProps.projectileDef.projectile.damageAmountBase);
			stringBuilder.AppendLine();
			stringBuilder.Append("Range: " + verbProps.range);
			stringBuilder.AppendLine();
			stringBuilder.Append("Accuracy: " + verbProps.AccuracySummaryString);
			stringBuilder.AppendLine();
			if (verbProps.burstShotCount > 1)
			{
				stringBuilder.Append("Automatic fire. Shots per burst: " + verbProps.burstShotCount);
			}
			else
			{
				stringBuilder.Append("Single-shot");
			}
			stringBuilder.AppendLine();
			stringBuilder.Append("Aim time: " + verbProps.warmupTicks.TickstoSecondsString());
			return stringBuilder.ToString();
		}
	}

	protected override int ShotsPerBurst => verbProps.burstShotCount;

	protected override void InitCast()
	{
		base.InitCast();
		if (base.OwnerIsPawn && base.OwnerPawn.skills != null)
		{
			float xp = 10f;
			if (currentTarget.Thing != null && currentTarget.Thing.def.eType == EntityType.Pawn)
			{
				xp = ((!currentTarget.Thing.HostileTo(owner)) ? 50f : 200f);
			}
			base.OwnerPawn.skills.Learn(SkillDefOf.Shooting, xp);
		}
	}

	protected override bool TryShotSpecialEffect()
	{
		if (base.TryShotSpecialEffect())
		{
			MoteMaker.ThrowFlash(owner.Position, "ShotFlash", 9f);
			return true;
		}
		return false;
	}
}
