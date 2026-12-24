using System;
using UnityEngine;

namespace Verse.AI;

public static class CastPositionFinder
{
	private const float BaseAIPreference = 0.3f;

	private const float MinimumPreferredRange = 5f;

	private const float OptimalRangeFactor = 0.8f;

	private const float OptimalRangeFactorImportance = 0.3f;

	private static CastPositionRequest req;

	private static IntVec3 moverLoc;

	private static IntVec3 targetLoc;

	private static Verb verb;

	private static float rangeFromTarget;

	private static float rangeFromTargetSquared;

	private static float optimalRangeSquared;

	private static float rangeFromMoverToCellSquared;

	private static float rangeFromTargetToSquareSquared;

	public static bool TryFindCastPosition(CastPositionRequest newReq, out IntVec3 dest)
	{
		dest = Find.Map.Center;
		req = newReq;
		moverLoc = req.caster.Position;
		targetLoc = req.target.Position;
		verb = req.verb;
		if (verb == null)
		{
			Log.Error(string.Concat(req.caster, " tried to find casting position without a verb."));
			return false;
		}
		IntRect wholeMap = IntRect.WholeMap;
		if (req.maxRangeFromMover > 0.01f)
		{
			int num = Mathf.CeilToInt(req.maxRangeFromMover);
			IntRect otherRect = new IntRect(moverLoc.x - num, moverLoc.z - num, num * 2 + 1, num * 2 + 1);
			wholeMap.ClipInsideRect(otherRect);
		}
		int num2 = Mathf.CeilToInt(req.maxRangeFromTarget);
		IntRect otherRect2 = new IntRect(targetLoc.x - num2, targetLoc.z - num2, num2 * 2 + 1, num2 * 2 + 1);
		wholeMap.ClipInsideRect(otherRect2);
		if (req.maxRangeFromFlag > 0.01f)
		{
			int num3 = Mathf.CeilToInt(req.maxRangeFromFlag);
			IntRect otherRect3 = new IntRect(targetLoc.x - num3, targetLoc.z - num3, num3 * 2 + 1, num3 * 2 + 1);
			wholeMap.ClipInsideRect(otherRect3);
		}
		IntVec3 intVec = moverLoc;
		float num4 = 0.001f;
		bool flag = false;
		float num5 = req.maxRangeFromMover * req.maxRangeFromMover;
		float num6 = req.maxRangeFromTarget * req.maxRangeFromTarget;
		float num7 = req.maxRangeFromFlag * req.maxRangeFromFlag;
		rangeFromTarget = (req.caster.Position - req.target.Position).LengthHorizontalFast;
		rangeFromTargetSquared = (req.caster.Position - req.target.Position).LengthHorizontalSquared;
		optimalRangeSquared = verb.verbProps.range * 0.8f * (verb.verbProps.range * 0.8f);
		foreach (IntVec3 item in wholeMap)
		{
			if (num5 > 0.01f)
			{
				rangeFromMoverToCellSquared = (item - req.caster.Position).LengthHorizontalSquared;
				if (rangeFromMoverToCellSquared > num5)
				{
					continue;
				}
			}
			if ((double)num7 > 0.01 && (item - req.defendHome).LengthHorizontalSquared > num7)
			{
				continue;
			}
			if (num6 > 0.01f)
			{
				rangeFromTargetToSquareSquared = (item - req.target.Position).LengthHorizontalSquared;
				if (rangeFromTargetToSquareSquared > num6)
				{
					continue;
				}
			}
			if (item.Standable() && verb.CanHitTargetFrom(item, new TargetPack(req.target)) && !Find.PawnDestinationManager.DestinationIsReserved(item, req.caster) && req.caster.Position.CanReach(item, PathMode.OnSquare, RegionTraverseParameters.For(req.caster, canBash: false)))
			{
				float num8 = AIPreferenceAtFrom(item);
				if (num8 > num4)
				{
					flag = true;
					intVec = item;
					num4 = num8;
				}
				if (Debug.isDebugBuild && DebugDrawSettings.drawCastPositionSearch)
				{
					Find.DebugDrawer.FlashCell(item, ((int)(num8 * 100f)).ToString(), (int)(num8 * 100f));
				}
			}
		}
		if (flag)
		{
			dest = intVec;
			return true;
		}
		return false;
	}

	private static float AIPreferenceAtFrom(IntVec3 c)
	{
		if (Find.ThingGrid.CellContains(c, EntityType.Fire))
		{
			return -1f;
		}
		float num = 0.3f;
		if (req.caster.kindDef.aiAvoidCover)
		{
			num += 8f - CoverUtility.SimpleCoverScoreAt(c);
		}
		if (req.wantCoverFromTarget)
		{
			num += CoverUtility.CoverGiverSetAtFrom(c, req.target.Position).overallBlockChance;
		}
		float num2 = 1f;
		float num3 = (req.caster.Position - c).LengthHorizontalFast;
		if (rangeFromTarget > 100f)
		{
			num3 -= rangeFromTarget - 100f;
			if (num3 < 0f)
			{
				num3 = 0f;
			}
		}
		num2 = Mathf.Pow(0.967f, num3);
		num *= num2;
		float num4 = 1f;
		float num5 = Math.Abs(rangeFromTargetToSquareSquared - optimalRangeSquared) / optimalRangeSquared;
		num5 = 1f - num5;
		num5 = 0.7f + 0.3f * num5;
		num4 *= num5;
		if (rangeFromTargetToSquareSquared < 25f)
		{
			num4 *= 0.5f;
		}
		num *= num4;
		if (rangeFromMoverToCellSquared > rangeFromTargetSquared)
		{
			num *= 0.4f;
		}
		return num;
	}
}
