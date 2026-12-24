using System;
using System.Collections.Generic;

namespace RimWorld;

public static class NameShuffleDatabase
{
	private static List<NameBank> nameBanks;

	public static List<NameBank> AllNameBanks => nameBanks;

	static NameShuffleDatabase()
	{
		nameBanks = new List<NameBank>();
		foreach (int value in Enum.GetValues(typeof(NameCategory)))
		{
			nameBanks.Add(new NameBank((NameCategory)value));
		}
	}

	public static NameBank BankOf(NameCategory BankID)
	{
		return nameBanks[(int)BankID];
	}
}
