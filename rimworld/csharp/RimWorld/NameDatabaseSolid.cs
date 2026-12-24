using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class NameDatabaseSolid
{
	private const float PreferredNameChance = 0.5f;

	private static Dictionary<GenderPossibility, List<PawnName>> solidNames;

	static NameDatabaseSolid()
	{
		solidNames = new Dictionary<GenderPossibility, List<PawnName>>();
		foreach (int value in Enum.GetValues(typeof(GenderPossibility)))
		{
			solidNames.Add((GenderPossibility)value, new List<PawnName>());
		}
	}

	public static void AddPlayerContentName(PawnName newName, GenderPossibility genderPos)
	{
		solidNames[genderPos].Add(newName);
	}

	public static PawnName RandomUnusedSolidName(Gender gender)
	{
		List<PawnName> list = solidNames[GenderPossibility.Either];
		List<PawnName> list2 = ((gender != Gender.Male) ? solidNames[GenderPossibility.Female] : solidNames[GenderPossibility.Male]);
		float num = ((float)list.Count + 0.1f) / ((float)(list.Count + list2.Count) + 0.1f);
		List<PawnName> list3 = ((!(Rand.Value < num)) ? list2 : list);
		if (Rand.Value < 0.5f)
		{
			string prefName = Prefs.RandomPreferredName;
			if (prefName != null)
			{
				List<PawnName> list4 = list3.Where((PawnName name) => name.last == prefName && !name.UsedThisGame).ToList();
				if (list4.Count > 0)
				{
					return list4.RandomListElement();
				}
			}
		}
		int num2 = 0;
		PawnName pawnName = null;
		do
		{
			if (list3.Count == 0)
			{
				Log.Warning(string.Concat("Empty solid pawn name list for gender: ", gender, "."));
				return null;
			}
			pawnName = list3.RandomListElement();
			if (!pawnName.UsedThisGame)
			{
				return pawnName;
			}
			num2++;
		}
		while (num2 <= 30);
		return null;
	}
}
