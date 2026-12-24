using System.Collections.Generic;
using System.Reflection;
using RimWorld;
using UnityEngine;
using VerseBase;

namespace Verse;

public static class GenUI
{
	public const float SPad = 8f;

	public const float Pad = 10f;

	public const float GapTiny = 4f;

	public const float Gap = 17f;

	public const float GapWide = 26f;

	public const float ListSpacing = 28f;

	public const float MouseAttachIconSize = 32f;

	public const float MouseAttachIconOffset = 8f;

	public const float ScrollBarWidth = 16f;

	private const float MouseIconSize = 32f;

	private const float MouseIconOffset = 12f;

	public const float PawnDirectClickRadius = 0.4f;

	public static readonly Vector2 TradeableDrawSize;

	public static readonly Color MouseoverColor;

	public static readonly Vector2 MaxWinSize;

	public static readonly Material MouseoverBracketMaterial;

	public static readonly Texture2D HighlightTex;

	public static readonly Texture2D DarkTransparentTex;

	public static readonly Texture2D TextBGBlack;

	public static readonly Texture2D ArrowTexRight;

	public static readonly Texture2D ArrowTexLeft;

	public static readonly Texture2D GrayTextBG;

	public static readonly Texture2D WinExpandWidget;

	private static Texture2D lineTexAA;

	private static Rect lineRect;

	private static Material lineMat;

	private static readonly Vector2 PieceBarSize;

	static GenUI()
	{
		TradeableDrawSize = new Vector2(150f, 45f);
		MouseoverColor = new Color(0.3f, 0.7f, 0.9f);
		MaxWinSize = new Vector2(1010f, 754f);
		MouseoverBracketMaterial = MaterialPool.MatFrom("UI/Overlays/MouseoverBracketTex", MatBases.MetaOverlay);
		HighlightTex = MaterialMaker.NewSolidColorTexture(new Color(1f, 1f, 1f, 0.1f));
		DarkTransparentTex = MaterialMaker.NewSolidColorTexture(new Color(0f, 0f, 0f, 0.1f));
		TextBGBlack = ContentFinder<Texture2D>.Get("UI/Widgets/TextBGBlack");
		ArrowTexRight = ContentFinder<Texture2D>.Get("UI/Widgets/ArrowRight");
		ArrowTexLeft = ContentFinder<Texture2D>.Get("UI/Widgets/ArrowLeft");
		GrayTextBG = ContentFinder<Texture2D>.Get("UI/Overlays/GrayTextBG");
		WinExpandWidget = ContentFinder<Texture2D>.Get("UI/Widgets/WinExpandWidget");
		lineTexAA = null;
		lineRect = new Rect(0f, 0f, 1f, 1f);
		lineMat = null;
		PieceBarSize = new Vector2(100f, 17f);
		lineTexAA = new Texture2D(1, 3, TextureFormat.ARGB32, mipmap: false);
		Color color = new Color(1f, 1f, 1f, 0f);
		lineTexAA.SetPixel(0, 0, color);
		lineTexAA.SetPixel(0, 1, Color.white);
		lineTexAA.SetPixel(0, 2, color);
		lineTexAA.Apply();
		lineMat = (Material)typeof(GUI).GetMethod("get_blendMaterial", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);
	}

	public static void SetLabelAlign(TextAnchor a)
	{
		Text.Alignment = a;
	}

	public static void ResetLabelAlign()
	{
		Text.Alignment = TextAnchor.UpperLeft;
	}

	public static Vector2 AbsMousePosition()
	{
		Vector2 result = Input.mousePosition;
		result.y = (float)Screen.height - result.y;
		return result;
	}

	public static Vector2 AbsUIPositionOf(Vector2 localPos)
	{
		Vector2 mousePosition = Event.current.mousePosition;
		Vector2 vector = AbsMousePosition();
		Vector2 vector2 = mousePosition - vector;
		return localPos - vector2;
	}

	public static void DrawLine(Vector2 start, Vector2 end, Color color, float width)
	{
		float num = end.x - start.x;
		float num2 = end.y - start.y;
		float num3 = Mathf.Sqrt(num * num + num2 * num2);
		if (!(num3 < 0.01f))
		{
			width *= 3f;
			float num4 = width * num2 / num3;
			float num5 = width * num / num3;
			Matrix4x4 identity = Matrix4x4.identity;
			identity.m00 = num;
			identity.m01 = 0f - num4;
			identity.m03 = start.x + 0.5f * num4;
			identity.m10 = num2;
			identity.m11 = num5;
			identity.m13 = start.y - 0.5f * num5;
			GL.PushMatrix();
			GL.MultMatrix(identity);
			Graphics.DrawTexture(lineRect, lineTexAA, lineRect, 0, 0, 0, 0, color, lineMat);
			GL.PopMatrix();
		}
	}

	public static void DrawLineHorizontal(Vector2 start, float length)
	{
		Rect position = new Rect(start.x, start.y, length, 1f);
		GUI.DrawTexture(position, BaseContent.WhiteTex);
	}

	public static void DrawLineVertical(Vector2 start, float length)
	{
		Rect position = new Rect(start.x, start.y, 1f, length);
		GUI.DrawTexture(position, BaseContent.WhiteTex);
	}

	public static void DrawBox(Rect drawRect)
	{
		DrawBox(drawRect, 1);
	}

	public static void DrawBox(Rect drawRect, int thickness)
	{
		Vector2 vector = new Vector2(drawRect.x, drawRect.y);
		Vector2 vector2 = new Vector2(drawRect.x + drawRect.width, drawRect.y + drawRect.height);
		if (vector.x > vector2.x)
		{
			float x = vector.x;
			vector.x = vector2.x;
			vector2.x = x;
		}
		if (vector.y > vector2.y)
		{
			float y = vector.y;
			vector.y = vector2.y;
			vector2.y = y;
		}
		Vector3 vector3 = vector2 - vector;
		Texture2D whiteTex = BaseContent.WhiteTex;
		GUI.DrawTexture(new Rect(vector.x, vector.y, thickness, vector3.y), whiteTex);
		GUI.DrawTexture(new Rect(vector2.x - (float)thickness, vector.y, thickness, vector3.y), whiteTex);
		GUI.DrawTexture(new Rect(vector.x + (float)thickness, vector.y, vector3.x - (float)(thickness * 2), thickness), whiteTex);
		GUI.DrawTexture(new Rect(vector.x + (float)thickness, vector2.y - (float)thickness, vector3.x - (float)(thickness * 2), thickness), whiteTex);
	}

	public static void DrawMouseAttachment(Texture2D iconTex, string text)
	{
		Vector2 mousePosition = Event.current.mousePosition;
		float num = mousePosition.y + 12f;
		if (iconTex != null)
		{
			Rect position = new Rect(mousePosition.x + 12f, num, 32f, 32f);
			GUI.DrawTexture(position, iconTex);
			num += position.height;
		}
		if (text != string.Empty)
		{
			Rect rect = new Rect(mousePosition.x + 12f, num, 200f, 9999f);
			Widgets.Label(rect, text);
		}
	}

	public static void RenderMouseoverBracket()
	{
		Vector3 position = Gen.MouseWorldCell().ToVector3ShiftedWithAltitude(AltitudeLayer.MetaOverlays);
		Graphics.DrawMesh(MeshPool.plane10, position, Quaternion.identity, MouseoverBracketMaterial, 0);
	}

	public static void DrawStatusLevel(StatusLevel status, Rect rect)
	{
		GUI.BeginGroup(rect);
		Rect rect2 = new Rect(0f, 2f, rect.width, 25f);
		Widgets.Label(rect2, status.Label);
		Vector2 pieceBarSize = PieceBarSize;
		float x = pieceBarSize.x;
		Vector2 pieceBarSize2 = PieceBarSize;
		Rect rect3 = new Rect(100f, 3f, x, pieceBarSize2.y);
		Widgets.FillableBar(rect3, status.PercentFull);
		Widgets.FillableBarChangeArrows(rect3, status.RateOfChange);
		GUI.EndGroup();
		TooltipHandler.TipRegion(rect, status.GetTooltip());
		if (rect.Contains(Event.current.mousePosition))
		{
			GUI.DrawTexture(rect, HighlightTex);
		}
	}

	public static void AbsorbAllInput()
	{
		if (Event.current.type == EventType.MouseDown || Event.current.type == EventType.MouseUp || Event.current.type == EventType.KeyDown || Event.current.type == EventType.KeyUp || Event.current.type == EventType.ScrollWheel)
		{
			Event.current.Use();
		}
	}

	public static bool TryGetClickTargetUnderMouse(TargetingParameters clickParams, out TargetPack pack)
	{
		List<Thing> list = ThingsUnderMouse(0.8f, clickParams);
		if (list.Count > 0)
		{
			pack = new TargetPack(list[0]);
			return true;
		}
		TargetPack targetPack = new TargetPack(Gen.MouseWorldCell());
		if (clickParams.CanTarget(targetPack))
		{
			pack = targetPack;
			return true;
		}
		pack = null;
		return false;
	}

	public static List<Thing> ThingsUnderMouse(float PawnWideClickRadius, TargetingParameters ClickParams)
	{
		IntVec3 c = Gen.MouseWorldCell();
		Vector3 vector = Gen.MouseWorldPosVector3();
		List<Thing> list = new List<Thing>();
		List<Pawn> list2 = new List<Pawn>();
		foreach (Pawn allPawn in Find.ListerPawns.AllPawns)
		{
			if ((allPawn.DrawPos - vector).MagnitudeHorizontal() < 0.4f && ClickParams.CanTarget(new TargetPack(allPawn)))
			{
				list2.Add(allPawn);
			}
		}
		list2.Sort(CompareThingsByDistanceToMousePointer);
		foreach (Pawn item in list2)
		{
			list.Add(item);
		}
		List<Thing> list3 = new List<Thing>();
		foreach (Thing item2 in Find.ThingGrid.ThingsAt(c))
		{
			if (!list.Contains(item2) && ClickParams.CanTarget(new TargetPack(item2)))
			{
				list3.Add(item2);
			}
		}
		list3.Sort(CompareThingsByDrawAltitude);
		foreach (Thing item3 in list3)
		{
			list.Add(item3);
		}
		List<Thing> list4 = new List<Thing>();
		foreach (Pawn allPawn2 in Find.ListerPawns.AllPawns)
		{
			if ((allPawn2.DrawPos - vector).MagnitudeHorizontal() < PawnWideClickRadius && ClickParams.CanTarget(new TargetPack(allPawn2)))
			{
				list4.Add(allPawn2);
			}
		}
		list4.Sort(CompareThingsByDistanceToMousePointer);
		foreach (Thing item4 in list4)
		{
			if (!list.Contains(item4))
			{
				list.Add(item4);
			}
		}
		list.RemoveAll((Thing t) => !t.SpawnedInWorld);
		return list;
	}

	private static int CompareThingsByDistanceToMousePointer(Thing A, Thing B)
	{
		Vector3 vector = Gen.MouseWorldPosVector3();
		float num = (A.DrawPos - vector).MagnitudeHorizontalSquared();
		float num2 = (B.DrawPos - vector).MagnitudeHorizontalSquared();
		if (num < num2)
		{
			return -1;
		}
		if (num == num2)
		{
			return 0;
		}
		return 1;
	}

	private static int CompareThingsByDrawAltitude(Thing A, Thing B)
	{
		if (A.def.altitude < B.def.altitude)
		{
			return 1;
		}
		if (A.def.altitude == B.def.altitude)
		{
			return 0;
		}
		return -1;
	}

	public static Rect GetInnerRect(this Rect rect)
	{
		return rect.GetInnerRect(17f);
	}

	public static Rect GetInnerRect(this Rect rect, float margin)
	{
		return new Rect(rect.x + margin, rect.y + margin, rect.width - margin * 2f, rect.height - margin * 2f);
	}

	public static Rect AtZero(this Rect rect)
	{
		return new Rect(0f, 0f, rect.width, rect.height);
	}

	public static void AbsorbClicksInRect(Rect r)
	{
		if (Event.current.type == EventType.MouseDown && r.Contains(Event.current.mousePosition))
		{
			Event.current.Use();
		}
	}
}
