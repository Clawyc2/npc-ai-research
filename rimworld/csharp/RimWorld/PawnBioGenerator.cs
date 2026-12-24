using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class PawnBioGenerator
{
	private const float SolidBioChance = 0.25f;

	private const float PreferredNameChance = 0.4f;

	public static void GiveAppropriateBioTo(Pawn pawn, FactionDef factionType)
	{
		if (Rand.Value < 0.25f)
		{
			if (!TryGiveSolidBioTo(pawn, factionType))
			{
				GiveShuffledBioTo(pawn, factionType);
			}
		}
		else
		{
			GiveShuffledBioTo(pawn, factionType);
		}
	}

	private static void GiveShuffledBioTo(Pawn pawn, FactionDef factionType)
	{
		pawn.story.name = PawnNameMaker.GenerateName(pawn);
		SetBackstoryInSlot(pawn, BackstorySlot.Childhood, ref pawn.story.childhood, factionType);
		SetBackstoryInSlot(pawn, BackstorySlot.Adulthood, ref pawn.story.adulthood, factionType);
	}

	private static void SetBackstoryInSlot(Pawn pawn, BackstorySlot slot, ref Backstory backstory, FactionDef factionType)
	{
		if (!(from kvp in BackstoryDatabase.allBackstories
			where kvp.Value.shuffleable && kvp.Value.spawnCategories.Contains(factionType.backstoryCategory) && kvp.Value.slot == slot
			select kvp.Value).TryRandomElement(out backstory))
		{
			Log.Error(string.Concat("No shuffled ", slot, " found for ", pawn, " of ", factionType, ". Defaulting."));
			backstory = BackstoryDatabase.allBackstories.Where((KeyValuePair<string, Backstory> kvp) => kvp.Value.slot == slot).RandomElement().Value;
		}
	}

	private static bool TryGiveSolidBioTo(Pawn pawn, FactionDef factionType)
	{
		string backstoryCategory = factionType.backstoryCategory;
		PawnBio pawnBio = TryGetRandomUnusedSolidBioFor(backstoryCategory);
		if (pawnBio == null)
		{
			return false;
		}
		if (pawnBio.name.first == "Tynan" && pawnBio.name.last == "Sylvester" && Rand.Value < 0.8f)
		{
			pawnBio = TryGetRandomUnusedSolidBioFor(backstoryCategory);
		}
		if (pawnBio == null)
		{
			return false;
		}
		pawn.story.name = pawnBio.name;
		pawn.gender = pawnBio.ResolveGender();
		pawn.story.childhood = pawnBio.childhood;
		pawn.story.adulthood = pawnBio.adulthood;
		return true;
	}

	private static PawnBio TryGetRandomUnusedSolidBioFor(string backstoryCategory)
	{
		IEnumerable<PawnBio> source = SolidBioDatabase.allBios.Where((PawnBio bio) => !bio.name.UsedThisGame && bio.adulthood.spawnCategories.Any((string cat) => cat == backstoryCategory));
		if (Rand.Value < 0.4f)
		{
			string prefName = Prefs.RandomPreferredName;
			if (!prefName.NullOrEmpty())
			{
				source = source.Where((PawnBio bio) => bio.name.last == prefName);
			}
		}
		if (source.TryRandomElement(out var foundItem))
		{
			return foundItem;
		}
		return null;
	}
}
