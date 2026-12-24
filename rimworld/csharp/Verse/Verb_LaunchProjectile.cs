using RimWorld;
using UnityEngine;

namespace Verse;

public class Verb_LaunchProjectile : Verb
{
	protected override bool TryShotSpecialEffect()
	{
		if (!TryFindShootLineFromTo(owner.Position, currentTarget, out var shootLine))
		{
			return false;
		}
		Vector3 drawPos = owner.DrawPos;
		Projectile projectile = (Projectile)ThingMaker.MakeThing(verbProps.projectileDef);
		GenSpawn.Spawn(projectile, shootLine.source);
		float num = verbProps.forcedMissRadius;
		float lengthHorizontalSquared = (currentTarget.Loc - owner.Position).LengthHorizontalSquared;
		if (lengthHorizontalSquared < 9f)
		{
			num = 0f;
		}
		else if (lengthHorizontalSquared < 25f)
		{
			num *= 0.5f;
		}
		else if (lengthHorizontalSquared < 49f)
		{
			num *= 0.8f;
		}
		if (num > 0.5f)
		{
			int max = GenRadial.NumCellsInRadius(verbProps.forcedMissRadius);
			int num2 = Rand.Range(0, max);
			if (num2 > 0)
			{
				IntVec3 intVec = currentTarget.Loc + GenRadial.RadialPattern[num2];
				projectile.canFreeIntercept = true;
				projectile.Launch(owner, drawPos, intVec, equipment);
				return true;
			}
		}
		HitReport hitReport = HitReportFor(currentTarget);
		if (Rand.Value > hitReport.TotalNonWildShotChance)
		{
			shootLine.ChangeDestToMissWild();
			projectile.canFreeIntercept = true;
			projectile.Launch(owner, drawPos, shootLine.dest, equipment);
			return true;
		}
		if (Rand.Value > hitReport.HitChanceThroughCover && currentTarget.Thing != null && currentTarget.Thing.def.eType == EntityType.Pawn)
		{
			Thing thing = hitReport.covers.RandomBlockingCoverWeighted();
			projectile.canFreeIntercept = true;
			projectile.Launch(owner, drawPos, new TargetPack(thing), equipment);
			return true;
		}
		if (currentTarget.Thing != null)
		{
			projectile.Launch(owner, drawPos, new TargetPack(currentTarget.Thing), equipment);
		}
		else
		{
			projectile.Launch(owner, drawPos, new TargetPack(shootLine.dest), equipment);
		}
		return true;
	}

	public HitReport HitReportFor(TargetPack target)
	{
		IntVec3 loc = target.Loc;
		HitReport hitReport = new HitReport();
		hitReport.shotDistance = (loc - owner.Position).LengthHorizontal;
		hitReport.target = target;
		if (!verbProps.canMiss)
		{
			hitReport.hitChanceThroughSkill = 1f;
			hitReport.covers = new CoverGiverSet();
		}
		else
		{
			float f = 1f;
			if (base.OwnerIsPawn)
			{
				f = SkillNeedDef.Named("ShootingAccuracy").FactorFor(base.OwnerPawn);
			}
			hitReport.hitChanceThroughSkill = Mathf.Pow(f, hitReport.shotDistance);
			if (hitReport.hitChanceThroughSkill < 0.0201f)
			{
				hitReport.hitChanceThroughSkill = 0.0201f;
			}
			if (base.OwnerIsPawn)
			{
				hitReport.hitChanceThroughSightEfficiency = base.OwnerPawn.healthTracker.GetEfficiency(PawnActivity.Sight);
			}
			hitReport.hitChanceThroughEquipment = verbProps.HitMultiplierAtDist(hitReport.shotDistance);
			hitReport.forcedMissRadius = verbProps.forcedMissRadius;
			hitReport.covers = CoverUtility.CoverGiverSetAtFrom(loc, owner.Position);
			hitReport.targetLighting = Find.GlowGrid.PsychGlowAt(loc);
			hitReport.hitChanceThroughWeather = Find.WeatherManager.CurWeatherAccuracyMultiplier;
			if (target.HasThing && target.Thing is Pawn)
			{
				hitReport.hitChanceThroughTargetSize = ((Pawn)target.Thing).def.targetHitChanceFactor;
			}
		}
		return hitReport;
	}

	public override float HighlightFieldRadiusAroundTarget()
	{
		return verbProps.projectileDef.projectile.explosionRadius;
	}
}
