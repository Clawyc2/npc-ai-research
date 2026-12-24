using UnityEngine;
using Verse;

namespace RimWorld.Planet;

public abstract class WorldRenderMode
{
	private const int WorldTextureSize = 4096;

	private Camera renderCam;

	private RenderTexture renderTex;

	public abstract string Label { get; }

	public Texture WorldTex
	{
		get
		{
			if (renderTex == null)
			{
				RegenerateTexture();
			}
			return renderTex;
		}
	}

	public abstract void DrawWorldMeshes();

	public void RegenerateTexture()
	{
		Rand.Seed = Find.World.info.Seed;
		if (renderCam == null)
		{
			GameObject gameObject = new GameObject("WorldRenderCamera_" + Label, typeof(Camera));
			renderCam = gameObject.camera;
			WorldRenderCam worldRenderCam = renderCam.gameObject.AddComponent<WorldRenderCam>();
			worldRenderCam.renderMode = this;
			renderCam.backgroundColor = Color.blue;
			gameObject.transform.rotation = Quaternion.LookRotation(Vector3.down, Vector3.forward);
			renderCam.orthographic = true;
			renderCam.aspect = 1f;
		}
		float num = Mathf.Max(Find.World.Size.x, Find.World.Size.z);
		renderCam.gameObject.transform.position = new Vector3(num / 2f, 50f, num / 2f);
		renderCam.orthographicSize = num / 2f;
		Camera current = Camera.current;
		if (current != null)
		{
			current.enabled = false;
		}
		renderCam.enabled = true;
		RenderWorldTexture();
		renderCam.enabled = false;
		Object.Destroy(renderCam);
		if (current != null)
		{
			current.enabled = true;
		}
	}

	private void RenderWorldTexture()
	{
		renderTex = new RenderTexture(4096, 4096, 0, RenderTextureFormat.RGB565, RenderTextureReadWrite.Default);
		renderCam.targetTexture = renderTex;
		renderCam.Render();
		renderCam.targetTexture = null;
	}

	public void Notify_WorldChanged()
	{
		if (renderTex != null && renderTex.IsCreated())
		{
			renderTex.Release();
		}
		renderTex = null;
	}

	protected Vector3 WorldLocToSceneLocAdjusted(IntVec2 sq)
	{
		return new Vector3((float)sq.x + 0.5f, 0f, (float)sq.z + 0.5f);
	}
}
