using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;

namespace Verse;

public static class MapInitData
{
	public static bool startedFromEntry;

	public static string mapToLoad;

	public static StorytellerDef chosenStoryteller;

	public static float challengeScale;

	public static int mapSize;

	public static List<Pawn> colonists;

	public static string loadedVersion;

	public static IntVec2 mapWorldCoords;

	private static int debug_loadsSinceReset;

	public static bool StartedDirectInEditor => mapToLoad.NullOrEmpty() && !startedFromEntry;

	static MapInitData()
	{
		colonists = new List<Pawn>();
		debug_loadsSinceReset = 0;
		Reset();
	}

	public static void Reset()
	{
		ThingIDCounter.Clear();
		startedFromEntry = false;
		mapToLoad = null;
		chosenStoryteller = null;
		challengeScale = -1f;
		mapSize = 250;
		colonists.Clear();
		loadedVersion = null;
		mapWorldCoords = IntVec2.Invalid;
		debug_loadsSinceReset = 0;
	}

	public static void ChooseDecentLandingSite()
	{
		mapWorldCoords = WorldSquareFinder.RandomDecentLandingSite();
	}

	public static void ChooseDefaultStoryteller()
	{
		chosenStoryteller = DefDatabase<StorytellerDef>.GetNamed("Cassandra");
		if (chosenStoryteller == null)
		{
			chosenStoryteller = DefDatabase<StorytellerDef>.AllDefs.OrderBy((StorytellerDef d) => d.listOrder).First();
		}
	}

	public static void ChooseDefaultChallengeScale()
	{
		List<Tuple<string, float>> list = ChallengeScaleUtility.ChallengeScaleOptions().ToList();
		challengeScale = list[Mathf.FloorToInt(list.Count / 2)].Second;
	}

	public static void GenerateDefaultColonists()
	{
		do
		{
			colonists.Clear();
			for (int i = 0; i < 3; i++)
			{
				colonists.Add(PawnGenerator.GeneratePawn("Colonist", Faction.OfColony));
			}
		}
		while (!AnyoneCanDoBasicWorks());
	}

	public static void Notify_MapInited()
	{
		debug_loadsSinceReset++;
		if (debug_loadsSinceReset > 1)
		{
			Log.Warning("Failed to reset map init params.");
		}
	}

	public static bool AnyoneCanDoBasicWorks()
	{
		if (colonists.Count == 0)
		{
			return false;
		}
		WorkTypeDef[] array = new WorkTypeDef[4]
		{
			WorkTypeDefOf.Hauling,
			WorkTypeDefOf.Construction,
			WorkTypeDefOf.Mining,
			WorkTypeDefOf.Mining
		};
		WorkTypeDef[] array2 = array;
		WorkTypeDef wt;
		for (int i = 0; i < array2.Length; i++)
		{
			wt = array2[i];
			if (!colonists.Any((Pawn col) => !col.story.WorkTypeIsDisabled(wt)))
			{
				return false;
			}
		}
		return true;
	}

	public static Pawn RegeneratePawn(Pawn p)
	{
		Pawn pawn = PawnGenerator.GeneratePawn("Colonist", Faction.OfColony);
		colonists[colonists.IndexOf(p)] = pawn;
		return pawn;
	}
}
