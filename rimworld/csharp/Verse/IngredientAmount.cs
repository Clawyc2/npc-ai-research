namespace Verse;

public class IngredientAmount
{
	public ThingFilter filter = new ThingFilter();

	public int count = 1;

	public override string ToString()
	{
		return "(" + count + "x " + filter.ToString() + ")";
	}

	public void ResolveReferences()
	{
		filter.ResolveReferences();
	}
}
