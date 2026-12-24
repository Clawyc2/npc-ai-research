using Verse;

namespace RimWorld;

public class Thought : Saveable
{
	public ThoughtDef def;

	public float strength = 1f;

	public int age;

	public bool Expired => age > def.duration;

	public Thought()
	{
	}

	public Thought(ThoughtDef def)
	{
		this.def = def;
	}

	public float BaseEffectOn(ThoughtEffectType EfType)
	{
		if (EfType == ThoughtEffectType.Mood)
		{
			return def.baseMoodEffect;
		}
		return 0f;
	}

	public float TotalEffectMultiplier(Pawn pawn)
	{
		float num = strength;
		if (def.effectMultiplyingStat != null)
		{
			num *= 1f + pawn.story.traits.TotalTraitsEffectOnStat(def.effectMultiplyingStat);
		}
		return num;
	}

	public virtual void ExposeData()
	{
		Scribe_Defs.LookDef(ref def, "def");
		Scribe_Values.LookValue(ref age, "age", 1);
		Scribe_Values.LookValue(ref strength, "strength", 1f);
	}

	public void ThoughtInterval()
	{
		age += 150;
	}

	public void Renew()
	{
		age = 0;
	}

	public override string ToString()
	{
		return "(" + def.defName + ", strength=" + strength + ", age=" + age + ")";
	}
}
