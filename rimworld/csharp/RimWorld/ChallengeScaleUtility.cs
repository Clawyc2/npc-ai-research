using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld;

public class ChallengeScaleUtility
{
	public static IEnumerable<Tuple<string, float>> ChallengeScaleOptions()
	{
		yield return new Tuple<string, float>("ChallengeScale_BuilderMode".Translate(), 0.05f);
		yield return new Tuple<string, float>("ChallengeScale_Casual".Translate(), 0.25f);
		yield return new Tuple<string, float>("ChallengeScale_Rough".Translate(), 0.6f);
		yield return new Tuple<string, float>("ChallengeScale_Challenge".Translate(), 1f);
		yield return new Tuple<string, float>("ChallengeScale_SeriousChallegne".Translate(), 1.3f);
		yield return new Tuple<string, float>("ChallengeScale_ExtremeChallenge".Translate(), 1.6f);
	}

	public static string LabelOfScale(float challengeScale)
	{
		foreach (Tuple<string, float> item in ChallengeScaleOptions())
		{
			if (Mathf.Abs(item.Second - challengeScale) < 1E-05f)
			{
				return item.First;
			}
		}
		Log.Error("Unknown challengeScale " + challengeScale);
		return challengeScale.ToStringPercent();
	}
}
