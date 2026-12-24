using System.Collections.Generic;
using System.Text;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimWorld;

public class WorldInterface
{
	private const float MinPixelsToDrag = 5f;

	private const float MouseDragDollySpeed = 0.0015f;

	private const float MouseScrollWheelZoomSpeed = 3.5f;

	private const float KeyZoomSpeed = 20f;

	private const float KeyDollySpeed = 0.1f;

	public IntVec2 selectedSquare = IntVec2.Invalid;

	private WorldView worldView;

	private bool viewDragging;

	private Vector2 viewDragStartLoc;

	private static readonly Texture2D SelectedSquareOverlay = ContentFinder<Texture2D>.Get("UI/World/SelectedWorldSquare");

	private static readonly Texture2D CurMapSquareOverlay = ContentFinder<Texture2D>.Get("UI/World/MapWorldSquare");

	public WorldInterface()
	{
		if (Game.Mode == GameMode.OnMap)
		{
			selectedSquare = Find.Map.WorldCoords;
			return;
		}
		if (MapInitData.mapWorldCoords.IsValid && !Find.World.InBounds(MapInitData.mapWorldCoords))
		{
			Log.Error("Map world coords were out of bounds.");
			MapInitData.mapWorldCoords = IntVec2.Invalid;
		}
		selectedSquare = MapInitData.mapWorldCoords;
	}

	public void Draw(Rect mainRect)
	{
		Rect rect = new Rect(mainRect);
		rect.width = 200f;
		rect.yMin += 30f;
		DrawControlPane(rect);
		Rect rect2 = new Rect(mainRect);
		rect2.xMin += 204f;
		rect2.yMin += 30f;
		DrawWorldView(rect2);
		Rect rect3 = new Rect(rect2);
		rect3.height = 30f;
		rect3.y -= 30f;
		Text.Alignment = TextAnchor.MiddleCenter;
		Text.Font = GameFont.Small;
		Widgets.Label(rect3, Find.World.info.name);
		Text.Alignment = TextAnchor.UpperLeft;
	}

	private void DrawControlPane(Rect rect)
	{
		Text.Font = GameFont.Small;
		Text.Alignment = TextAnchor.UpperLeft;
		GUI.BeginGroup(rect);
		if (selectedSquare.IsValid)
		{
			Rect rect2 = new Rect(0f, 0f, rect.width, 400f);
			DrawSquareInfo(rect2, selectedSquare);
		}
		Rect butRect = new Rect(0f, 400f, 80f, 32f);
		if (Widgets.TextButton(butRect, "WorldRenderMode".Translate()))
		{
			List<FloatMenuOption> list = new List<FloatMenuOption>();
			foreach (WorldRenderMode allMode in WorldRenderModeDatabase.AllModes)
			{
				WorldRenderMode localMode = allMode;
				FloatMenuOption item = new FloatMenuOption(localMode.Label, delegate
				{
					Find.World.renderer.CurMode = localMode;
				});
				list.Add(item);
			}
			Find.LayerStack.Add(new Layer_FloatMenu(list));
		}
		Rect rect3 = new Rect(butRect.xMax, butRect.y, rect.width - butRect.xMax, butRect.height);
		Text.Alignment = TextAnchor.MiddleCenter;
		Widgets.Label(rect3, Find.World.renderer.CurMode.Label);
		Text.Alignment = TextAnchor.UpperLeft;
		GUI.EndGroup();
	}

	private void DrawSquareInfo(Rect rect, IntVec2 sq)
	{
		if (selectedSquare.IsValid)
		{
			Rect butRect = new Rect(rect.x, rect.y, 24f, 24f);
			if (Widgets.ImageButton(butRect, ButtonTex.Info))
			{
				Find.LayerStack.Add(new Dialog_DefCard(Find.World.grid.Get(selectedSquare).biome, null));
			}
			rect.yMin += 28f;
		}
		StringBuilder stringBuilder = new StringBuilder();
		WorldSquare worldSquare = Find.World.grid.Get(sq);
		if (Prefs.DevMode)
		{
			stringBuilder.AppendLine("Debug coords: " + sq);
		}
		Vector2 vector = Find.World.LongLatOf(sq);
		stringBuilder.AppendLine(vector.x.ToString("F2") + "°E " + vector.y.ToString("F2") + "°N");
		stringBuilder.AppendLine("Elevation".Translate() + ": " + worldSquare.elevation.ToString("F0") + "m");
		stringBuilder.AppendLine("AvgTemp".Translate() + ": " + worldSquare.temperature.ToStringTemperatire());
		if (!worldSquare.biome.canLand)
		{
			stringBuilder.AppendLine(worldSquare.biome.label);
		}
		else
		{
			stringBuilder.AppendLine("Biome".Translate() + ": " + worldSquare.biome.label);
			stringBuilder.AppendLine("Terrain".Translate() + ": " + worldSquare.hilliness);
			stringBuilder.AppendLine("Rainfall".Translate() + ": " + worldSquare.rainfall.ToString("F0") + "mm");
		}
		IntRot intRot = Find.World.CoastDirectionAt(sq);
		if (intRot.IsValid)
		{
			stringBuilder.AppendLine(("HasCoast" + intRot.ToString()).Translate());
		}
		if (!worldSquare.biome.implemented)
		{
			stringBuilder.AppendLine();
			stringBuilder.AppendLine(worldSquare.biome.label + " " + "BiomeNotImplemented".Translate());
		}
		Widgets.Label(rect, stringBuilder.ToString());
	}

	private void DrawWorldView(Rect worldRect)
	{
		Widgets.DrawWindow(worldRect);
		worldRect = worldRect.GetInnerRect(1f);
		GUI.BeginGroup(worldRect);
		Rect outRect = new Rect(0f, 0f, worldRect.width, worldRect.height);
		if (worldView == null)
		{
			worldView = new WorldView(outRect, Find.World.Size.ToVector2() * 0.5f, Find.World.Size.x);
			Find.World.renderer.SetView(worldView);
		}
		Find.World.renderer.Draw();
		if (Event.current.button == 0 && Event.current.type == EventType.MouseDown)
		{
			TrySelectWorldSquare(worldView.WorldSquareAt(Event.current.mousePosition));
		}
		if (Event.current.type == EventType.KeyDown)
		{
			if (Event.current.keyCode == KeyBinds.worldDollyDown)
			{
				worldView.TryDolly(new Vector2(0f, -1f) * 0.1f * worldView.worldRectWidth);
			}
			else if (Event.current.keyCode == KeyBinds.worldDollyUp)
			{
				worldView.TryDolly(new Vector2(0f, 1f) * 0.1f * worldView.worldRectWidth);
			}
			else if (Event.current.keyCode == KeyBinds.worldDollyLeft)
			{
				worldView.TryDolly(new Vector2(1f, 0f) * 0.1f * worldView.worldRectWidth);
			}
			else if (Event.current.keyCode == KeyBinds.worldDollyRight)
			{
				worldView.TryDolly(new Vector2(-1f, 0f) * 0.1f * worldView.worldRectWidth);
			}
			else if (Event.current.keyCode == KeyBinds.worldZoomIn)
			{
				worldView.TryZoom(-20f);
			}
			else if (Event.current.keyCode == KeyBinds.worldZoomOut)
			{
				worldView.TryZoom(20f);
			}
		}
		if (Event.current.button == 2)
		{
			if (Event.current.type == EventType.MouseDown && outRect.Contains(Event.current.mousePosition))
			{
				viewDragging = true;
				viewDragStartLoc = Event.current.mousePosition;
				Event.current.Use();
			}
			if (Event.current.type == EventType.MouseUp)
			{
				viewDragging = false;
				Event.current.Use();
			}
			if (Event.current.type == EventType.MouseDrag)
			{
				if (viewDragging && (viewDragStartLoc - Event.current.mousePosition).magnitude > 5f)
				{
					Vector2 delta = Event.current.delta;
					delta *= 0.0015f;
					delta *= worldView.worldRectWidth;
					worldView.TryDolly(delta);
				}
				Event.current.Use();
			}
		}
		if (Event.current.type == EventType.ScrollWheel)
		{
			worldView.TryZoom(Event.current.delta.y * 3.5f);
			Event.current.Use();
		}
		if (Event.current.type == EventType.MouseDown && Event.current.button == 1)
		{
			viewDragging = false;
			selectedSquare = IntVec2.Invalid;
			Event.current.Use();
		}
		if (selectedSquare.IsValid)
		{
			Vector2 vector = worldView.ScreenLocOf(selectedSquare);
			float pixelsPerWorldSquare = worldView.PixelsPerWorldSquare;
			Rect position = new Rect(vector.x - pixelsPerWorldSquare * 0.75f, vector.y - pixelsPerWorldSquare * 0.75f, pixelsPerWorldSquare * 1.5f, pixelsPerWorldSquare * 1.5f);
			GUI.DrawTexture(position, SelectedSquareOverlay);
		}
		if (Game.Mode == GameMode.OnMap)
		{
			Vector2 vector2 = worldView.ScreenLocOf(Find.Map.WorldCoords);
			float pixelsPerWorldSquare2 = worldView.PixelsPerWorldSquare;
			Rect position2 = new Rect(vector2.x - pixelsPerWorldSquare2 * 0.75f, vector2.y - pixelsPerWorldSquare2 * 0.75f, pixelsPerWorldSquare2 * 1.5f, pixelsPerWorldSquare2 * 1.5f);
			GUI.DrawTexture(position2, CurMapSquareOverlay);
		}
		GUI.EndGroup();
	}

	private bool TrySelectWorldSquare(IntVec2 sq)
	{
		if (!Find.World.InBounds(sq))
		{
			return false;
		}
		selectedSquare = sq;
		SoundDefOf.ThingSelected.PlayOneShotOnCamera();
		return true;
	}
}
