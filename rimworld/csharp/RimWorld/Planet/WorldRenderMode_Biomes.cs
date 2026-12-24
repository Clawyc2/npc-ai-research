using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld.Planet;

public class WorldRenderMode_Biomes : WorldRenderMode
{
	public override string Label => "WorldRenderModeBiomes".Translate();

	public override void DrawWorldMeshes()
	{
		foreach (BiomeDef allDef in DefDatabase<BiomeDef>.AllDefs)
		{
			allDef.BaseMaterial.SetPass(0);
			foreach (IntVec2 allSquare in Find.World.AllSquares)
			{
				if (Find.World.grid.Get(allSquare).biome == allDef)
				{
					Vector3 position = WorldLocToSceneLocAdjusted(allSquare);
					Graphics.DrawMeshNow(MeshPool.plane10, position, Quaternion.identity);
				}
			}
		}
	}
}
