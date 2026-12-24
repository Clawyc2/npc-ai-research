using Verse;

namespace RimWorld;

public class FactionRelation : Saveable
{
	public Faction other;

	public float goodwill = 100f;

	public bool hostile;

	public void ExposeData()
	{
		Scribe_References.LookReference(ref other, "other");
		Scribe_Values.LookValue(ref goodwill, "goodwill", 0f);
		Scribe_Values.LookValue(ref hostile, "hostile", defaultValue: false);
	}
}
