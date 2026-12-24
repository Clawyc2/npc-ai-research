using RimWorld;
using RimWorld.Planet;
using RimWorld.SquadAI;
using UnityEngine;
using Verse.AI;
using Verse.Sound;
using VerseBase;

namespace Verse;

public static class Find
{
	private static Root rootRoot;

	private static RootMap rootMap;

	private static RootEntry rootEntry;

	private static CameraMap cameraMap;

	private static Camera cameraMenu;

	private static CameraFade cameraFade;

	private static GameObject audioListenerDummy;

	public static Root RootRoot => rootRoot;

	public static RootEntry RootEntry => rootEntry;

	public static RootMap RootMap => rootMap;

	public static SoundRoot SoundRoot => rootRoot.soundRoot;

	public static RealTime RealTime => rootRoot.realTime;

	public static UIRoot UIRoot => rootRoot.uiRoot;

	public static SustainerManager SustainerManager => SoundRoot.sustainerManager;

	public static SampleOneShotManager SampleOneShotManager => SoundRoot.oneShotManager;

	public static UIEntryRoot UIEntryRoot => RootEntry.uiRoot as UIEntryRoot;

	public static UIMapRoot UIMapRoot => RootMap.uiRoot as UIMapRoot;

	public static LayerStack LayerStack => UIRoot.layers;

	public static Page_CharMaker CharMaker => LayerStack.FirstLayerOfType<Page_CharMaker>();

	public static MainTabsRoot MainTabsRoot => UIMapRoot.mainTabsRoot;

	public static TabInspect TabInspect => UIMapRoot.mainTabsRoot.tabInspect;

	public static Selector Selector => UIMapRoot.mainTabsRoot.tabInspect.selector;

	public static ThingOverlays ThingOverlays => UIMapRoot.thingOverlays;

	public static AlertsReadout Alerts => UIMapRoot.alerts;

	public static Camera Camera => (Game.Mode != GameMode.OnMap) ? CameraMenu : CameraMap.camera;

	public static Camera CameraMenu => cameraMenu;

	public static CameraMap CameraMap => cameraMap;

	public static CameraFade CameraFade => cameraFade;

	public static ColorCorrectionCurves CameraColor => CameraMap.GetComponent<ColorCorrectionCurves>();

	public static GameObject AudioListenerDummy => audioListenerDummy;

	public static Map Map
	{
		get
		{
			if (rootMap == null)
			{
				return null;
			}
			return rootMap.curMap;
		}
	}

	public static TickManager TickManager => Map.tickManager;

	public static ResourceCounter ResourceCounter => Map.resourceCounter;

	public static ThingGrid ThingGrid => Map.thingGrid;

	public static BuildingGrid BuildingGrid => Map.buildingGrid;

	public static CoverGrid CoverGrid => Map.coverGrid;

	public static FogGrid FogGrid => Map.fogGrid;

	public static GlowGrid GlowGrid => Map.glowGrid;

	public static ListerThings ListerThings => Map.listerThings;

	public static ListerBuildings ListerBuildings => Map.listerBuildings;

	public static ThingDrawManager DrawManager => Map.drawManager;

	public static PawnDestinationManager PawnDestinationManager => Map.pawnDestinationManager;

	public static TooltipGiverList TooltipGiverList => Map.tooltipGiverList;

	public static ResearchManager ResearchManager => Map.researchManager;

	public static ReservationManager Reservations => Map.reservationManager;

	public static DesignationManager DesignationManager => Map.designationManager;

	public static BrainManager SquadBrianManager => Map.aiSquadBrainManager;

	public static DebugDrawer DebugDrawer => Map.debugDrawer;

	public static ColonyInfo BaseStats => Map.colonyInfo;

	public static PassingShipManager VisitorManager => Map.visitorManager;

	public static Storyteller Storyteller => Map.storyteller;

	public static StoryWatcher StoryWatcher => Map.storyWatcher;

	public static TutorNoteManager TutorNoteManager => Map.tutorNoteManager;

	public static ConceptTracker ConceptTracker => Map.conceptTracker;

	public static SlotGroupManager SlotGroupManager => Map.slotGroupManager;

	public static RegionGrid RegionGrid => Map.regionGrid;

	public static GameEnder GameEnder => Map.gameEnder;

	public static ColonyInfo ColonyInfo => Map.colonyInfo;

	public static LetterStack LetterStack => Map.letterStack;

	public static MapDrawer MapDrawer => Map.mapDrawer;

	public static TerrainGrid TerrainGrid => Map.terrainGrid;

	public static PathGrid PathGrid => Map.pathGrid;

	public static RoofGrid RoofGrid => Map.roofGrid;

	public static MapConditionManager MapConditionManager => Map.mapConditionManager;

	public static BoolGrid HomeRegionGrid => Map.homeRegionGrid;

	public static BoolGrid NoRoofRegionGrid => Map.noRoofRegionGrid;

	public static FertilityGrid FertilityGrid => Map.fertilityGrid;

	public static WeatherManager WeatherManager => Map.weatherManager;

	public static PlaySettings PlaySettings => Map.playSettings;

	public static ZoneManager ZoneManager => Map.zoneManager;

	public static MapMusicManager MusicManagerMap => Map.musicManagerMap;

	public static History History => Map.history;

	public static ListerPawns ListerPawns => Map.listerPawns;

	public static World World => Current.World;

	public static WorldSquare MapWorldSquare => World.grid.Get(MapInitData.mapWorldCoords);

	public static FactionManager FactionManager => World.factionManager;

	public static void ResetBaseReferences()
	{
		rootRoot = null;
		rootMap = null;
		rootEntry = null;
		cameraMap = null;
		cameraMenu = null;
		cameraFade = null;
		audioListenerDummy = GameObject.Find("AudioListenerDummy");
		cameraFade = GameObject.Find("CameraFadeDummy").GetComponent<CameraFade>();
		if (Application.loadedLevelName == "Entry")
		{
			cameraMenu = GameObject.Find("CameraMenu").GetComponent<Camera>();
			rootEntry = GameObject.Find("GameCoreDummy").GetComponent<RootEntry>();
			rootRoot = rootEntry;
		}
		if (Application.loadedLevelName == "Gameplay")
		{
			cameraMap = GameObject.Find("CameraMap").GetComponent<CameraMap>();
			rootMap = GameObject.Find("GameCoreDummy").GetComponent<RootMap>();
			rootRoot = rootMap;
		}
	}
}
