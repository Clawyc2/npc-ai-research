using System.Collections.Generic;
using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld;

public static class SelectionDrawer
{
	private const float SelJumpDuration = 0.07f;

	private const float SelJumpDistance = 0.2f;

	private static Dictionary<object, float> selectTimes = new Dictionary<object, float>();

	private static readonly Material SelectionBracketMat = MaterialPool.MatFrom("UI/Overlays/SelectionBracket", MatBases.MetaOverlay);

	public static void Notify_Selected(object t)
	{
		selectTimes[t] = Time.realtimeSinceStartup;
	}

	public static void Clear()
	{
		selectTimes.Clear();
	}

	public static void DrawSelectionOverlays()
	{
		foreach (object item in Find.Selector.Selected)
		{
			DrawSelectionBracketFor(item);
			if (item is Thing thing)
			{
				thing.DrawExtraSelectionOverlays();
				if (thing is Pawn pawn && pawn.UnderPlayerControl && pawn.pather.curPath != null)
				{
					pawn.pather.curPath.DrawPath();
				}
			}
		}
	}

	private static void DrawSelectionBracketFor(object obj)
	{
		if (obj is Zone zone)
		{
			GenDraw.DrawFieldEdges(zone.Cells);
		}
		if (obj is Thing thing)
		{
			Vector3[] array = new Vector3[4]
			{
				default(Vector3),
				default(Vector3),
				default(Vector3),
				default(Vector3)
			};
			Vector3 vector = thing.TrueCenter();
			if (thing is Pawn pawn)
			{
				vector = pawn.drawer.DrawPos;
			}
			Vector2 vector2 = thing.RotatedSize.ToVector2() * 0.5f;
			Vector2 vector3 = vector2;
			vector3.x -= 0.5f;
			vector3.y -= 0.5f;
			float num = 1f - (Time.realtimeSinceStartup - selectTimes[thing]) / 0.07f;
			if (num < 0f)
			{
				num = 0f;
			}
			float num2 = num * 0.2f;
			vector3.x += num2;
			vector3.y += num2;
			ref Vector3 reference = ref array[0];
			reference = new Vector3(vector.x - vector3.x, 0f, vector.z - vector3.y);
			ref Vector3 reference2 = ref array[1];
			reference2 = new Vector3(vector.x + vector3.x, 0f, vector.z - vector3.y);
			ref Vector3 reference3 = ref array[2];
			reference3 = new Vector3(vector.x + vector3.x, 0f, vector.z + vector3.y);
			ref Vector3 reference4 = ref array[3];
			reference4 = new Vector3(vector.x - vector3.x, 0f, vector.z + vector3.y);
			int num3 = 0;
			for (int i = 0; i < 4; i++)
			{
				array[i].y = Altitudes.AltitudeFor(AltitudeLayer.MetaOverlays);
				Quaternion rotation = Quaternion.AngleAxis(num3, Vector3.up);
				Graphics.DrawMesh(MeshPool.plane10, array[i], rotation, SelectionBracketMat, 0);
				num3 -= 90;
			}
		}
	}
}
