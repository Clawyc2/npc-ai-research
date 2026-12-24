using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld.Planet;

public class WorldRenderMode_Temperature : WorldRenderMode
{
	public override string Label => "WorldRenderModeTemperature".Translate();

	public override void DrawWorldMeshes()
	{
		foreach (IntVec2 allSquare in Find.World.AllSquares)
		{
			WorldSquare worldSquare = Find.World.grid.Get(allSquare);
			if (worldSquare.biome == BiomeDefOf.Ocean)
			{
				WorldMaterials.OverlayModeMatOcean.SetPass(0);
			}
			else
			{
				WorldMaterials.MatForTemperature(worldSquare.temperature).SetPass(0);
			}
			Vector3 position = WorldLocToSceneLocAdjusted(allSquare);
			Graphics.DrawMeshNow(MeshPool.plane10, position, Quaternion.identity);
		}
	}
}
