using System;
using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public class BodyPartDef : Def
{
	public List<string> activities;

	public int health = 100;

	public float oldInjuryBaseChance = 0.2f;

	public bool skinCovered;

	public bool isSolid;

	public bool useDestroyedOutLabel;

	[Unsaved]
	private List<Pair<PawnActivity, string>> activityPairs;

	public IEnumerable<Pair<PawnActivity, string>> Activities
	{
		get
		{
			if (activityPairs == null)
			{
				CacheActivities();
			}
			for (int i = 0; i < activityPairs.Count; i++)
			{
				yield return activityPairs[i];
			}
		}
	}

	public int GetMaxHealth(Pawn pawn)
	{
		return Mathf.CeilToInt((float)health * pawn.def.race.healthScale);
	}

	private void CacheActivities()
	{
		activityPairs = new List<Pair<PawnActivity, string>>();
		try
		{
			if (activities == null)
			{
				return;
			}
			for (int i = 0; i < activities.Count; i++)
			{
				string[] array = activities[i].Split('_');
				PawnActivity first = PawnActivity.Consciousness;
				string second = string.Empty;
				if (array.Length >= 1)
				{
					first = (PawnActivity)(int)ParseHelper.FromString(array[0], typeof(PawnActivity));
				}
				if (array.Length >= 2)
				{
					second = array[1];
				}
				activityPairs.Add(new Pair<PawnActivity, string>(first, second));
			}
		}
		catch (Exception ex)
		{
			Log.Error("Could not cache Pawn activities: " + ex.Message);
		}
	}
}
