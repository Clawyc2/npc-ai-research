using System.Linq;
using RimWorld;
using RimWorld.Planet;

namespace Verse;

public static class MapIniter_NewGame
{
	public static void InitNewGeneratedMap()
	{
		string text = GenText.ToCommaList(LoadedModManager.LoadedMods.Select((Mod mod) => mod.name));
		Log.Message("Initializing new game with mods " + text);
		if (!MapInitData.startedFromEntry)
		{
			LoadRandomWorld();
			MapInitData.ChooseDefaultStoryteller();
			MapInitData.ChooseDefaultChallengeScale();
			Rand.RandomizeSeedFromTime();
			MapInitData.ChooseDecentLandingSite();
			MapInitData.GenerateDefaultColonists();
			MapInitData.mapSize = 150;
		}
		Find.RootMap.curMap = new Map();
		Find.Map.generating = true;
		Find.Map.info.Size = new IntVec3(MapInitData.mapSize, 1, MapInitData.mapSize);
		Find.Map.info.worldCoords = MapInitData.mapWorldCoords;
		Find.Map.storyteller = new Storyteller(MapInitData.chosenStoryteller, MapInitData.challengeScale);
		MapIniterUtility.ReinitStaticMapComponents_PreConstruct();
		Find.Map.ConstructComponents();
		MapIniterUtility.ReinitStaticMapComponents_PostConstruct();
		MapGenerator.GenerateContentsIntoCurrentMap();
		MapIniterUtility.FinalizeMapInit();
		Find.Map.generating = false;
		Find.CameraMap.JumpTo(MapGenerator.PlayerStartSpot);
		if (MapInitData.startedFromEntry)
		{
			Find.MusicManagerMap.disabled = true;
			DiaNode diaNode = new DiaNode("GameStartDialog".Translate());
			DiaOption diaOption = new DiaOption();
			diaOption.resolveTree = true;
			diaOption.action = delegate
			{
				Find.MusicManagerMap.ForceSilenceFor(7f);
				Find.MusicManagerMap.disabled = false;
			};
			diaOption.playClickSound = false;
			diaNode.options.Add(diaOption);
			Dialog_NodeTree dialog_NodeTree = new Dialog_NodeTree(diaNode);
			dialog_NodeTree.soundClose = SoundDef.Named("GameStartSting");
			Find.UIMapRoot.layers.Add(dialog_NodeTree);
		}
	}

	private static void LoadRandomWorld()
	{
		string fullName = SavedWorldsDatabase.AllWorldFiles.RandomElement().FullName;
		WorldLoader.LoadWorldFromFile(fullName, finalize: true);
	}
}
