namespace Verse;

public static class CoverUtility
{
	public const float CoverPercent_Corner = 0.75f;

	public static CoverGiverSet CoverGiverSetAtFrom(IntVec3 targetLoc, IntVec3 shooterLoc)
	{
		CoverGiverSet coverGiverSet = new CoverGiverSet();
		foreach (IntVec3 item in targetLoc.AdjacentSquares8WayInBounds())
		{
			CoverGiver coverGiver = AdjustedCoverGiverInSquare(shooterLoc, targetLoc, item);
			if (coverGiver != null)
			{
				coverGiverSet.AddCover(coverGiver);
			}
		}
		return coverGiverSet;
	}

	private static CoverGiver AdjustedCoverGiverInSquare(IntVec3 shooterLoc, IntVec3 targetLoc, IntVec3 adjSq)
	{
		CoverGiver coverGiver = RawCoverGiverIn(adjSq);
		if (coverGiver == null)
		{
			return null;
		}
		if (shooterLoc == targetLoc)
		{
			return null;
		}
		float angleFlat = (shooterLoc - targetLoc).AngleFlat;
		float angleFlat2 = (adjSq - targetLoc).AngleFlat;
		float num = GenGeo.AngleDifferenceBetween(angleFlat2, angleFlat);
		if (!targetLoc.AdjacentToCardinal(adjSq))
		{
			num *= 1.75f;
		}
		float blockChance = coverGiver.BlockChance;
		if (num < 15f)
		{
			blockChance *= 1f;
		}
		else if (num < 27f)
		{
			blockChance *= 0.8f;
		}
		else if (num < 40f)
		{
			blockChance *= 0.6f;
		}
		else if (num < 52f)
		{
			blockChance *= 0.4f;
		}
		else
		{
			if (!(num < 65f))
			{
				return null;
			}
			blockChance *= 0.2f;
		}
		float lengthHorizontal = (shooterLoc - adjSq).LengthHorizontal;
		if (lengthHorizontal < 1.9f)
		{
			blockChance *= 0.3333f;
		}
		else if (lengthHorizontal < 2.9f)
		{
			blockChance *= 0.66666f;
		}
		return new CoverGiver(coverGiver.Thing, blockChance);
	}

	public static CoverGiver RawCoverGiverIn(IntVec3 sq)
	{
		Thing thing = Find.CoverGrid.CoverAt(sq);
		if (thing != null)
		{
			if (thing.def.Fillage == FillCategory.Full)
			{
				return new CoverGiver(thing, 0.75f);
			}
			return new CoverGiver(thing, thing.def.fillPercent);
		}
		return null;
	}

	public static float SimpleCoverScoreAt(IntVec3 Sq)
	{
		float num = 0f;
		foreach (IntVec3 item in Sq.AdjacentSquares8WayInBounds())
		{
			CoverGiver coverGiver = RawCoverGiverIn(item);
			if (coverGiver != null)
			{
				num += coverGiver.BlockChance;
			}
		}
		return num;
	}
}
