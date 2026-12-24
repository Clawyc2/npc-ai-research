using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class NamesLoader
{
	private static bool loaded;

	public static void LoadNames()
	{
		if (!loaded)
		{
			loaded = true;
			NameBank nameBank = NameShuffleDatabase.BankOf(NameCategory.HumanStandard);
			nameBank.AddNamesFromFile(Gender.Male, NameSlot.First, "First_Male");
			nameBank.AddNamesFromFile(Gender.Female, NameSlot.First, "First_Female");
			nameBank.AddNamesFromFile(Gender.Male, NameSlot.Nick, "Nick_Male");
			nameBank.AddNamesFromFile(Gender.Female, NameSlot.Nick, "Nick_Female");
			nameBank.AddNamesFromFile(Gender.Sexless, NameSlot.Nick, "Nick_Unisex");
			nameBank.AddNamesFromFile(Gender.Sexless, NameSlot.Last, "Last");
			VerifyNameBanks();
		}
	}

	private static void VerifyNameBanks()
	{
		Action<IEnumerable<string>> action = delegate(IEnumerable<string> list)
		{
			List<string> list2 = (from x in list
				group x by x into g
				where g.Count() > 1
				select g.Key).ToList();
			foreach (string item in list2)
			{
				Log.Warning("Duplicated name: " + item);
			}
			foreach (string item2 in list)
			{
				if (item2.Trim() != item2)
				{
					Log.Warning("Trimmable whitespace on name: [" + item2 + "]");
				}
			}
		};
		foreach (NameBank allNameBank in NameShuffleDatabase.AllNameBanks)
		{
			foreach (List<string> allNameList in allNameBank.AllNameLists)
			{
				action(allNameList);
			}
		}
	}
}
