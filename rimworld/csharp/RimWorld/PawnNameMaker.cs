using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class PawnNameMaker
{
	private const float SolidNameChance = 0.5f;

	public const int MaxNameLength = 12;

	public const int MaxNickLength = 9;

	private const float NicknameChance = 0.15f;

	public static PawnName GenerateName(Pawn pawn)
	{
		if (pawn.Faction != null && pawn.Faction.def.pawnNameMaker != null)
		{
			IEnumerable<string> extantNames = ListerPawnNames.AllPawnsNamesEverUsed.Select((PawnName pn) => pn.ToString());
			string randomName = pawn.Faction.def.pawnNameMaker.GetRandomName(extantNames);
			return PawnName.FromString(randomName);
		}
		NamesLoader.LoadNames();
		if (pawn.RaceProps.nameCategory != 0)
		{
			if (Rand.Value < 0.5f)
			{
				PawnName pawnName = NameDatabaseSolid.RandomUnusedSolidName(pawn.gender);
				if (pawnName == null)
				{
					pawnName = GenerateShuffledName(pawn);
				}
				return pawnName;
			}
			return GenerateShuffledName(pawn);
		}
		Log.Error("No name making method for " + pawn);
		return PawnName.FromString(pawn.def.label);
	}

	private static PawnName GenerateShuffledName(Pawn pawn)
	{
		NameCategory nameCategory = pawn.RaceProps.nameCategory;
		if (nameCategory == NameCategory.NoName)
		{
			Log.Message("Can't create a name of type NoName. Defaulting to HumanStandard.");
			nameCategory = NameCategory.HumanStandard;
		}
		PawnName pawnName = new PawnName();
		NameBank nameBank = NameShuffleDatabase.BankOf(nameCategory);
		pawnName.last = nameBank.GetName(Gender.Sexless, NameSlot.Last);
		pawnName.first = nameBank.GetName(pawn.gender, NameSlot.First);
		if (Rand.Value < 0.15f)
		{
			Gender gender = pawn.gender;
			if (Rand.Value < 0.5f)
			{
				gender = Gender.Sexless;
			}
			pawnName.nick = nameBank.GetName(gender, NameSlot.Nick);
		}
		else if (Rand.Value < 0.5f)
		{
			pawnName.nick = pawnName.first;
		}
		else
		{
			pawnName.nick = pawnName.last;
		}
		return pawnName;
	}
}
