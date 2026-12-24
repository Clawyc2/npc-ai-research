using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public class TraitDef : Def
{
	public List<TraitDegreeData> degreeDatas = new List<TraitDegreeData>();

	public float commonality;

	public TraitDegreeData DataAtDegree(int degree)
	{
		for (int i = 0; i < degreeDatas.Count; i++)
		{
			if (degreeDatas[i].degree == degree)
			{
				return degreeDatas[i];
			}
		}
		Log.Error(defName + " found no data at degree " + degree + ", returning first defined.");
		return degreeDatas[0];
	}

	public override IEnumerable<string> ConfigErrors()
	{
		foreach (string item in base.ConfigErrors())
		{
			yield return item;
		}
		if (commonality < 0.001f)
		{
			yield return "TraitDef " + defName + " has 0 commonality.";
		}
		if (!degreeDatas.Any())
		{
			yield return defName + " has no degree datas.";
		}
		foreach (TraitDegreeData dd3 in degreeDatas)
		{
			if (degreeDatas.Where((TraitDegreeData dd2) => dd2.degree == dd3.degree).Count() > 1)
			{
				yield return defName + " has >1 datas for degree " + dd3.degree;
			}
		}
	}
}
