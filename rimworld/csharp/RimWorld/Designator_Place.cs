using System.Linq;
using UnityEngine;
using Verse;
using Verse.Sound;
using VerseBase;

namespace RimWorld;

public class Designator_Place : Designator
{
	private const float RotButSize = 64f;

	private const float RotButSpacing = 10f;

	private const float DragPriceDrawNumberX = 29f;

	public EntityDef entDefToPlace;

	public IntRot placingRot = IntRot.north;

	private static float middleMouseDownTime;

	private static readonly Texture2D RotLeftTex = ContentFinder<Texture2D>.Get("UI/Widgets/RotLeft");

	private static readonly Texture2D RotRightTex = ContentFinder<Texture2D>.Get("UI/Widgets/RotRight");

	private static readonly Vector2 DragPriceDrawOffset = new Vector2(19f, 17f);

	private static readonly Material InteractionCellMaterial = MaterialPool.MatFrom("UI/Overlays/InteractionCell");

	public override int DraggableDimensions => entDefToPlace.placingDraggableDimensions;

	public override string Label => entDefToPlace.label;

	public override string Desc => entDefToPlace.description;

	public override bool Visible
	{
		get
		{
			if (Game.godModeOn)
			{
				return true;
			}
			if (entDefToPlace.researchPrerequisite != null && !Find.ResearchManager.IsFinished(entDefToPlace.researchPrerequisite))
			{
				return false;
			}
			foreach (ThingDef buildingPrerequisite in entDefToPlace.buildingPrerequisites)
			{
				if (!Find.ListerBuildings.ColonistsHaveBuilding(buildingPrerequisite))
				{
					return false;
				}
			}
			return true;
		}
	}

	public Designator_Place(EntityDef entDefToPlace)
	{
		this.entDefToPlace = entDefToPlace;
		icon = entDefToPlace.uiIcon;
		iconProportions = entDefToPlace.size.ToVector2();
		iconOverdraw = entDefToPlace.overdraw;
		hotKey = entDefToPlace.designationHotKey;
		dragSound = SoundDef.Named("Drag_PlaceBuilding");
		designateSucceededSound = SoundDef.Named("DesignatePlaceBuildingSucceeded");
	}

	public override AcceptanceReport CanDesignateAt(IntVec3 loc)
	{
		return BlueprintPlaceUtility.CanPlaceBlueprintAt(entDefToPlace, loc, placingRot, Game.godModeOn);
	}

	public override void DesignateAtSingle(IntVec3 loc)
	{
		if (Game.godModeOn || entDefToPlace.workToBuild == 0f)
		{
			if (entDefToPlace.category == EntityCategory.Terrain)
			{
				Find.TerrainGrid.SetTerrain(loc, (TerrainDef)entDefToPlace);
			}
			else
			{
				Thing thing = ThingMaker.MakeThing((ThingDef)entDefToPlace);
				thing.SetFactionDirect(Faction.OfColony);
				GenSpawn.Spawn(thing, loc, placingRot);
			}
		}
		else
		{
			GenSpawn.OverwriteExistingThings(loc, placingRot, entDefToPlace.blueprintDef, reclaimResources: true);
			ConstructionUtility.PlaceBlueprintOf(entDefToPlace, loc, placingRot, Faction.OfColony);
			if (entDefToPlace == ThingDef.Named("OrbitalTradeBeacon"))
			{
				KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.BuildOrbitalTradeBeacon, KnowledgeAmount.Total);
			}
		}
		if (Find.TickManager.Paused)
		{
			return;
		}
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(loc, placingRot, entDefToPlace.size))
		{
			int num = Rand.RangeInclusive(4, 6);
			for (int i = 0; i < num; i++)
			{
				MoteMaker.ThrowDustPuff(item, 1f);
			}
		}
	}

	public override void DesOptionOnGUI()
	{
		base.DesOptionOnGUI();
		DoRotateControls();
		if (!UIPanel_Designation.InfoRect.Contains(GenUI.AbsMousePosition()))
		{
			DrawCurrentPriceAtMouse();
		}
	}

	private void DoRotateControls()
	{
		if (!entDefToPlace.rotatable)
		{
			return;
		}
		Rect rect = new Rect(0f, (float)(Screen.height - 35) - TabArchitect.winHeight - 230f - 90f, 200f, 90f);
		Widgets.DrawWindow(rect);
		bool flag = false;
		if (Event.current.button == 2)
		{
			if (Event.current.type == EventType.MouseDown)
			{
				middleMouseDownTime = Time.realtimeSinceStartup;
			}
			if (Event.current.type == EventType.MouseUp && Time.realtimeSinceStartup - middleMouseDownTime < 0.15f)
			{
				flag = true;
			}
		}
		GUI.BeginGroup(rect);
		RotationDirection rotationDirection = RotationDirection.None;
		Text.Alignment = TextAnchor.MiddleCenter;
		Text.Font = GameFont.Medium;
		Rect rect2 = new Rect(rect.width / 2f - 64f - 5f, 15f, 64f, 64f);
		if (Widgets.ImageButton(rect2, RotLeftTex) || (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Q))
		{
			SoundDefOf.TickLow.PlayOneShotOnCamera();
			rotationDirection = RotationDirection.Counterclockwise;
			Event.current.Use();
		}
		Widgets.Label(rect2, "Q");
		Rect rect3 = new Rect(rect.width / 2f + 5f, 15f, 64f, 64f);
		if (Widgets.ImageButton(rect3, RotRightTex) || (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.E) || flag)
		{
			SoundDefOf.TickHigh.PlayOneShotOnCamera();
			rotationDirection = RotationDirection.Clockwise;
			Event.current.Use();
		}
		Widgets.Label(rect3, "E");
		if (rotationDirection != 0)
		{
			placingRot.Rotate(rotationDirection);
		}
		GUI.EndGroup();
		GenUI.AbsorbClicksInRect(rect.GetInnerRect(-8f));
		Text.Alignment = TextAnchor.UpperLeft;
	}

	private void DrawCurrentPriceAtMouse()
	{
		DesignationDragger dragger = Find.UIMapRoot.mainTabsRoot.tabArchitect.selectedDesPanel.dragger;
		int num = ((!dragger.dragging) ? 1 : dragger.DragCells.Count());
		float num2 = 0f;
		Vector2 vector = Event.current.mousePosition + DragPriceDrawOffset;
		foreach (ThingAmount cost in entDefToPlace.costList)
		{
			float top = vector.y + num2;
			Rect position = new Rect(vector.x, top, 27f, 27f);
			GUI.DrawTexture(position, cost.thingDef.uiIcon);
			Rect rect = new Rect(vector.x + 29f, top, 999f, 29f);
			int num3 = num * cost.count;
			string text = num3.ToString();
			if (Find.ResourceCounter.CountedAmount(cost.thingDef) < num3)
			{
				GUI.color = Color.red;
				text = text + " (" + "NotEnoughStoredLower".Translate() + ")";
			}
			Text.Font = GameFont.Small;
			Text.Alignment = TextAnchor.MiddleLeft;
			Widgets.Label(rect, text);
			Text.Alignment = TextAnchor.UpperLeft;
			GUI.color = Color.white;
			num2 += 29f;
		}
	}

	public override void DesignatorUpdate()
	{
		GenDraw.DrawNoBuildEdgeRegion();
		IntVec3 intVec = Gen.MouseWorldCell();
		if (!UIPanel_Designation.InfoRect.Contains(GenUI.AbsMousePosition()))
		{
			if (entDefToPlace.category == EntityCategory.Terrain)
			{
				GenUI.RenderMouseoverBracket();
				return;
			}
			GhostDrawer.DrawGhostThing(color: (!CanDesignateAt(intVec).accepted) ? new Color(1f, 0f, 0f, 0.4f) : new Color(0.5f, 1f, 0.6f, 0.4f), loc: intVec, rot: placingRot, thingDef: (ThingDef)entDefToPlace, drawAltitude: AltitudeLayer.Blueprint);
			if (CanDesignateAt(intVec).accepted && entDefToPlace.specialDisplayRadius > 0.01f)
			{
				GenDraw.DrawRadiusRing(Gen.MouseWorldCell(), entDefToPlace.specialDisplayRadius);
			}
			if (entDefToPlace.hasInteractionSquare)
			{
				Vector3 position = Building.InteractionCellWhenAt(entDefToPlace, intVec, placingRot).ToVector3ShiftedWithAltitude(AltitudeLayer.MetaOverlays);
				Graphics.DrawMesh(MeshPool.plane10, position, Quaternion.identity, InteractionCellMaterial, 0);
			}
		}
		if (!(entDefToPlace is ThingDef thingDef) || (!thingDef.EverTransmitsPower && !thingDef.ConnectToPower))
		{
			return;
		}
		OverlayDrawHandler.DrawPowerGridOverlayThisFrame();
		if (thingDef.ConnectToPower)
		{
			CompPower compPower = PowerConnectionMaker.BestTransmitterForConnector(intVec);
			if (compPower != null)
			{
				PowerNetGraphics.RenderAnticipatedWirePieceConnecting(intVec, compPower.parent.Position);
			}
		}
	}
}
