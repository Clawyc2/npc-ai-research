using System.Text;
using Verse;

namespace RimWorld;

public class Trait : Saveable
{
	public TraitDef def;

	public int degree;

	public TraitDegreeData DataAtDegree => def.DataAtDegree(degree);

	public string Label => DataAtDegree.label;

	public Trait()
	{
	}

	public Trait(TraitDef def)
	{
		this.def = def;
	}

	public string TipString(Pawn pawn)
	{
		StringBuilder stringBuilder = new StringBuilder();
		TraitDegreeData dataAtDegree = DataAtDegree;
		stringBuilder.Append(GenText.TextAdjustedFor(pawn, dataAtDegree.description));
		if (dataAtDegree.statEffects != null)
		{
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			for (int i = 0; i < dataAtDegree.statEffects.Count; i++)
			{
				TraitStatEffect traitStatEffect = dataAtDegree.statEffects[i];
				string text = dataAtDegree.statEffects[i].value.ToStringByStyle(dataAtDegree.statEffects[i].stat.toStringStyle);
				string value = "   " + traitStatEffect.stat.label + " " + text;
				if (i < dataAtDegree.statEffects.Count - 1)
				{
					stringBuilder.AppendLine(value);
				}
				else
				{
					stringBuilder.Append(value);
				}
			}
		}
		return stringBuilder.ToString();
	}

	public void ExposeData()
	{
		Scribe_Defs.LookDef(ref def, "def");
		Scribe_Values.LookValue(ref degree, "degree", 0);
		if (Scribe.mode == LoadSaveMode.ResolvingCrossRefs && def == null)
		{
			def = DefDatabase<TraitDef>.GetRandom();
			degree = PawnGenerator.RandomTraitDegree(def);
		}
	}

	public override string ToString()
	{
		return "Trait(" + def.ToString() + "-" + degree + ")";
	}

	public float EffectOnStat(PawnStatDef stat)
	{
		float num = 0f;
		TraitDegreeData dataAtDegree = DataAtDegree;
		if (dataAtDegree.statEffects != null)
		{
			for (int i = 0; i < dataAtDegree.statEffects.Count; i++)
			{
				if (dataAtDegree.statEffects[i].stat == stat)
				{
					num += dataAtDegree.statEffects[i].value;
				}
			}
		}
		return num;
	}
}
