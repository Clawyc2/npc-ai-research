using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld.Planet;

public class WorldRenderMode_Full : WorldRenderMode
{
	public override string Label => "WorldRenderModeFull".Translate();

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
		WorldMaterials.matHill.SetPass(0);
		foreach (IntVec2 allSquare2 in Find.World.AllSquares)
		{
			Hilliness hilliness = Find.World.grid.Get(allSquare2).hilliness;
			if ((hilliness == Hilliness.SmallHills || hilliness == Hilliness.LargeHills) && !Find.World.grid.Get(allSquare2).biome.hideTerrain)
			{
				Graphics.DrawMeshNow(MeshPool.plane10, WorldLocToSceneLocAdjusted(allSquare2), Quaternion.identity);
			}
		}
		WorldMaterials.matMountain.SetPass(0);
		foreach (IntVec2 allSquare3 in Find.World.AllSquares)
		{
			if (Find.World.grid.Get(allSquare3).hilliness == Hilliness.Mountains && !Find.World.grid.Get(allSquare3).biome.hideTerrain)
			{
				int num = Rand.Range(2, 4);
				for (int i = 0; i < num; i++)
				{
					Vector3 position2 = WorldLocToSceneLocAdjusted(allSquare3);
					position2 += RandomFeatureOffset(0.4f);
					Graphics.DrawMeshNow(MeshPool.plane10, position2, Quaternion.identity);
				}
			}
		}
	}

	private Vector3 RandomFeatureOffset(float dist)
	{
		return new Vector3(1f, 0f, 1f) * dist * Rand.Value;
	}
}
