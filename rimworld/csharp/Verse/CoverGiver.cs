namespace Verse;

public class CoverGiver
{
	private Thing thingInt;

	private float blockChanceInt;

	public Thing Thing => thingInt;

	public float BlockChance => blockChanceInt;

	public CoverGiver(Thing thing, float blockChance)
	{
		thingInt = thing;
		blockChanceInt = blockChance;
	}
}
