using System;
using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class NameBank
{
	public NameCategory nameType;

	private List<string>[,] names;

	private static readonly int numGenders = Enum.GetValues(typeof(Gender)).Length;

	private static readonly int numSlots = Enum.GetValues(typeof(NameSlot)).Length;

	public IEnumerable<List<string>> AllNameLists
	{
		get
		{
			for (int i = 0; i < numGenders; i++)
			{
				for (int j = 0; j < numSlots; j++)
				{
					yield return names[i, j];
				}
			}
		}
	}

	public NameBank(NameCategory ID)
	{
		nameType = ID;
		names = new List<string>[numGenders, numSlots];
		for (int i = 0; i < numGenders; i++)
		{
			for (int j = 0; j < numSlots; j++)
			{
				names[i, j] = new List<string>();
			}
		}
	}

	public void AddNames(Gender gender, NameSlot slot, IEnumerable<string> namesToAdd)
	{
		foreach (string item in namesToAdd)
		{
			names[(int)gender, (int)slot].Add(item);
		}
	}

	public void AddNamesFromFile(Gender gender, NameSlot slot, string fileName)
	{
		AddNames(gender, slot, GenFile.LinesFromFile("Names/" + fileName));
	}

	public string GetName(Gender gender, NameSlot slot)
	{
		List<string> list = names[(int)gender, (int)slot];
		int num = 0;
		if (list.Count == 0)
		{
			Log.Error(string.Concat("Name list for gender=", gender, " slot=", slot, " is empty."));
			return "Errorname";
		}
		string text;
		do
		{
			text = list.RandomListElement();
			if (!IsUsed(text))
			{
				return text;
			}
			num++;
		}
		while (num <= 50);
		return text;
	}

	private bool IsUsed(string singleName)
	{
		foreach (PawnName item in ListerPawnNames.AllPawnsNamesEverUsed)
		{
			if (singleName == item.first || singleName == item.nick || singleName == item.last)
			{
				return true;
			}
		}
		return false;
	}
}
