using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using RimWorld.SquadAI;
using UnityEngine;
using Verse.AI;

namespace Verse;

public class Map
{
	private bool initialized;

	public bool generating;

	public MapInfo info = new MapInfo();

	public List<MapComponent> components = new List<MapComponent>();

	public TickManager tickManager;

	public ListerThings listerThings;

	public ListerBuildings listerBuildings;

	public ListerPawns listerPawns;

	public GameEnder gameEnder;

	public ThingGrid thingGrid;

	public CoverGrid coverGrid;

	public BuildingGrid buildingGrid;

	public ThingDrawManager drawManager;

	public MapDrawer mapDrawer;

	public FogGrid fogGrid;

	public ResearchManager researchManager;

	public PawnDestinationManager pawnDestinationManager;

	public TooltipGiverList tooltipGiverList;

	public BreakdownManager breakdownManager;

	public ReservationManager reservationManager;

	public DesignationManager designationManager;

	public BrainManager aiSquadBrainManager;

	public PassingShipManager visitorManager;

	public Storyteller storyteller;

	public TutorNoteManager tutorNoteManager;

	public SlotGroupManager slotGroupManager;

	public Autosaver autosaver;

	public RegionGrid regionGrid;

	public DebugDrawer debugDrawer;

	public ColonyInfo colonyInfo;

	public LetterStack letterStack;

	public GlowGrid glowGrid;

	public TerrainGrid terrainGrid;

	public PathGrid pathGrid;

	public RoofGrid roofGrid;

	public MapConditionManager mapConditionManager;

	public BoolGrid homeRegionGrid;

	public BoolGrid noRoofRegionGrid;

	public FertilityGrid fertilityGrid;

	public WeatherManager weatherManager;

	public PlaySettings playSettings;

	public ZoneManager zoneManager;

	public ConceptTracker conceptTracker;

	public ResourceCounter resourceCounter;

	public MapAmbientSound ambientSound;

	public MapMusicManager musicManagerMap;

	public StoryWatcher storyWatcher;

	public History history;

	public World World => Current.World;

	public IntVec3 Size => info.Size;

	public IntVec3 Center => new IntVec3(Size.x / 2, 0, Size.z / 2);

	public int Area => Size.x * Size.z;

	public IEnumerable<IntVec3> AllCells
	{
		get
		{
			for (int z = 0; z < Size.x; z++)
			{
				for (int y = 0; y < Size.y; y++)
				{
					for (int x = 0; x < Size.x; x++)
					{
						yield return new IntVec3(x, y, z);
					}
				}
			}
		}
	}

	public static bool Initialized
	{
		get
		{
			return Find.Map != null && Find.Map.initialized;
		}
		set
		{
			Find.Map.initialized = true;
		}
	}

	public WorldSquare WorldSquare => Find.World.grid.Get(info.worldCoords);

	public BiomeDef Biome => WorldSquare.biome;

	public IntVec2 WorldCoords => info.worldCoords;

	public IEnumerator<IntVec3> GetEnumerator()
	{
		foreach (IntVec3 allCell in AllCells)
		{
			yield return allCell;
		}
	}

	public void ConstructComponents()
	{
		listerThings = new ListerThings();
		listerBuildings = new ListerBuildings();
		listerPawns = new ListerPawns();
		tickManager = new TickManager();
		gameEnder = new GameEnder();
		thingGrid = new ThingGrid();
		coverGrid = new CoverGrid();
		buildingGrid = new BuildingGrid();
		drawManager = new ThingDrawManager();
		mapDrawer = new MapDrawer();
		tooltipGiverList = new TooltipGiverList();
		fogGrid = new FogGrid();
		glowGrid = new GlowGrid();
		pawnDestinationManager = new PawnDestinationManager();
		ambientSound = new MapAmbientSound();
		researchManager = new ResearchManager();
		breakdownManager = new BreakdownManager();
		reservationManager = new ReservationManager();
		designationManager = new DesignationManager();
		aiSquadBrainManager = new BrainManager();
		debugDrawer = new DebugDrawer();
		colonyInfo = new ColonyInfo();
		visitorManager = new PassingShipManager();
		tutorNoteManager = new TutorNoteManager();
		autosaver = new Autosaver();
		slotGroupManager = new SlotGroupManager();
		regionGrid = new RegionGrid();
		letterStack = new LetterStack();
		terrainGrid = new TerrainGrid();
		pathGrid = new PathGrid();
		roofGrid = new RoofGrid();
		mapConditionManager = new MapConditionManager();
		homeRegionGrid = new BoolGrid(MapChangeType.HomeRegion);
		noRoofRegionGrid = new BoolGrid(MapChangeType.NoRoofRegion);
		fertilityGrid = new FertilityGrid();
		weatherManager = new WeatherManager();
		playSettings = new PlaySettings();
		zoneManager = new ZoneManager();
		conceptTracker = new ConceptTracker();
		musicManagerMap = new MapMusicManager();
		resourceCounter = new ResourceCounter();
		storyWatcher = new StoryWatcher();
		history = new History();
		foreach (Type item2 in typeof(MapComponent).AllLeafSubclasses())
		{
			MapComponent item = (MapComponent)Activator.CreateInstance(item2);
			components.Add(item);
		}
	}

	public void ExposeComponents()
	{
		Scribe_Deep.LookDeep(ref colonyInfo, "colonyInfo");
		Scribe_Deep.LookDeep(ref playSettings, "playSettings");
		Scribe_Deep.LookDeep(ref Find.RootMap.realTime, "realTime");
		Scribe_Deep.LookDeep(ref storyWatcher, "storyWatcher");
		Scribe_Deep.LookDeep(ref gameEnder, "gameEnder");
		Scribe_Deep.LookDeep(ref letterStack, "letterStack");
		Scribe_Deep.LookDeep(ref tickManager, "tickManager");
		Scribe_Deep.LookDeep(ref weatherManager, "weatherManager");
		Scribe_Deep.LookDeep(ref researchManager, "researchManager");
		Scribe_Deep.LookDeep(ref storyteller, "storyteller");
		Scribe_Deep.LookDeep(ref reservationManager, "reservationManager");
		Scribe_Deep.LookDeep(ref designationManager, "designationManager");
		Scribe_Deep.LookDeep(ref aiSquadBrainManager, "aiKingManager");
		Scribe_Deep.LookDeep(ref visitorManager, "visitorManager");
		Scribe_Deep.LookDeep(ref tutorNoteManager, "tutorNoteManager");
		Scribe_Deep.LookDeep(ref conceptTracker, "conceptTracker");
		Scribe_Deep.LookDeep(ref mapConditionManager, "mapConditionManager");
		Scribe_Deep.LookDeep(ref fogGrid, "fogGrid");
		Scribe_Deep.LookDeep(ref roofGrid, "roofGrid");
		Scribe_Deep.LookDeep(ref terrainGrid, "terrainGrid");
		Scribe_Deep.LookDeep(ref homeRegionGrid, "homeRegionGrid", MapChangeType.HomeRegion);
		Scribe_Deep.LookDeep(ref noRoofRegionGrid, "noRoofRegionGrid", MapChangeType.NoRoofRegion);
		Scribe_Deep.LookDeep(ref zoneManager, "zoneManager");
		Scribe_Deep.LookDeep(ref history, "history");
		Scribe_Collections.LookList(ref components, "components", LookMode.Deep);
		Find.CameraMap.Expose();
	}

	public void MapUpdate()
	{
		tickManager.TickManagerUpdate();
		PowerNetManager.UpdatePowerNetsAndConnections_First();
		RoofCollapseChecker.RoofCollapseCheckerUpdate_First();
		regionGrid.UpdateClean();
		RegionAndRoomUpdater.ResolveRegionAndRoomChanges();
		glowGrid.GlowGridUpdate_First();
		letterStack.LettersUpdate();
		aiSquadBrainManager.SquadBrainManagerUpdate();
		mapDrawer.MapMeshDrawerUpdate_First();
		mapDrawer.DrawMapMesh();
		drawManager.DrawDynamicThings();
		MapEdgeClipDrawer.DrawClippers();
		designationManager.DrawDesignations();
		if (DebugDrawSettings.drawPawnDebug)
		{
			pawnDestinationManager.DrawDestinations();
			reservationManager.DebugDrawReservations();
		}
		debugDrawer.DebugDrawerUpdate();
		roofGrid.DebugDrawRoots();
		regionGrid.DebugDraw();
		conceptTracker.ConceptTrackerUpdate();
		OverlayDrawer.DrawAllOverlays();
		musicManagerMap.MusicUpdate();
		for (int i = 0; i < components.Count; i++)
		{
			components[i].MapComponentUpdate();
		}
	}

	public void MapCleanup()
	{
		foreach (Thing item in listerThings.AllThings.ToList())
		{
			item.Destroy();
		}
		AudioSource[] array = Find.CameraMap.GetComponents<AudioSource>();
		foreach (AudioSource obj in array)
		{
			UnityEngine.Object.Destroy(obj);
		}
	}

	public T GetComponent<T>() where T : MapComponent
	{
		for (int i = 0; i < components.Count; i++)
		{
			if (components[i] is T)
			{
				return (T)components[i];
			}
		}
		return (T)null;
	}
}
