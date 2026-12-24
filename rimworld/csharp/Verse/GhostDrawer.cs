using System.Collections.Generic;
using UnityEngine;
using VerseBase;

namespace Verse;

public static class GhostDrawer
{
	private static Dictionary<int, Material> ghostMatDict = new Dictionary<int, Material>();

	public static void DrawGhostThing(IntVec3 loc, IntRot rot, ThingDef thingDef, Color color, AltitudeLayer drawAltitude)
	{
		Quaternion rotation = ((thingDef.graphic != null && !thingDef.graphic.ShouldDrawRotated) ? Quaternion.identity : rot.AsQuat);
		Material material = GhostMatFor(thingDef, rot, color);
		Vector3 position = Gen.TrueCenter(loc, rot, thingDef.size, Altitudes.AltitudeFor(drawAltitude));
		Graphics.DrawMesh(thingDef.DrawMesh(rot), position, rotation, material, 0);
	}

	private static Material GhostMatFor(ThingDef thingDef, IntRot rot, Color col)
	{
		int key = MatWithColorHashCode(thingDef, rot, col);
		if (!ghostMatDict.ContainsKey(key))
		{
			Material material = new Material(MatBases.MetaOverlay);
			if (thingDef.linkDrawer != null || thingDef.eType == EntityType.Door)
			{
				material.mainTexture = thingDef.uiIcon;
			}
			else
			{
				material.mainTexture = thingDef.DrawMat(rot).mainTexture;
			}
			material.color = col;
			ghostMatDict.Add(key, material);
		}
		return ghostMatDict[key];
	}

	private static int MatWithColorHashCode(ThingDef thingDef, IntRot rot, Color color)
	{
		return thingDef.GetHashCode() * rot.GetHashCode() * color.GetHashCode();
	}
}
