using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld.Planet;

public class WorldRenderMode_Rainfall : WorldRenderMode
{
	public override string Label => "WorldRenderModeRainfall".Translate();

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
				WorldMaterials.MatForRainfallOverlay(worldSquare.rainfall).SetPass(0);
			}
			Vector3 position = WorldLocToSceneLocAdjusted(allSquare);
			Graphics.DrawMeshNow(MeshPool.plane10, position, Quaternion.identity);
		}
	}
}
