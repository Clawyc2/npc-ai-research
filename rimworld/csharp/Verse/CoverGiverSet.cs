using System.Collections.Generic;

namespace Verse;

public class CoverGiverSet
{
	public float overallBlockChance;

	public List<CoverGiver> givers = new List<CoverGiver>();

	public void AddCover(CoverGiver newGiver)
	{
		givers.Add(newGiver);
		overallBlockChance += (1f - overallBlockChance) * newGiver.BlockChance;
	}

	public Thing RandomBlockingCoverWeighted()
	{
		float num = 0f;
		foreach (CoverGiver giver in givers)
		{
			num += giver.BlockChance;
		}
		float num2 = Rand.Value * num;
		while (num2 > givers[0].BlockChance)
		{
			num2 -= givers[0].BlockChance;
			givers.RemoveAt(0);
		}
		return givers[0].Thing;
	}
}
