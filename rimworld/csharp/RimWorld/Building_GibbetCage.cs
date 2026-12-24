namespace RimWorld;

public class Building_GibbetCage : Building_Storage, ThoughtGiver
{
	public Thought GiveObservedThought()
	{
		if (base.Position.GetStorable() == null)
		{
			return new Thought_Observation(ThoughtDef.Named("ObservedGibbetCageEmpty"), this);
		}
		return null;
	}
}
