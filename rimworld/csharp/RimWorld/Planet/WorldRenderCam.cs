using UnityEngine;

namespace RimWorld.Planet;

public class WorldRenderCam : MonoBehaviour
{
	public WorldRenderMode renderMode;

	public void OnPostRender()
	{
		renderMode.DrawWorldMeshes();
	}
}
