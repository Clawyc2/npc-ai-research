using Verse;

namespace RimWorld;

public static class BillDrawUtility
{
	public static void TryDrawIngredientSearchRadiusOnMap(this Bill bill, IntVec3 center)
	{
		if (bill.ingredientSearchRadius < GenRadial.MaxRadialPatternRadius)
		{
			GenDraw.DrawRadiusRing(center, bill.ingredientSearchRadius);
		}
	}
}
