using UnityEngine;

namespace RimWorld.Planet;

public class WorldRenderer
{
	private WorldRenderMode curModeInt;

	private WorldView view;

	public Texture WorldTexture => CurMode.WorldTex;

	public WorldRenderMode CurMode
	{
		get
		{
			if (curModeInt == null)
			{
				curModeInt = WorldRenderModeDatabase.ModeOfType<WorldRenderMode_Full>();
			}
			return curModeInt;
		}
		set
		{
			curModeInt = value;
		}
	}

	public void Notify_WorldChanged()
	{
		foreach (WorldRenderMode allMode in WorldRenderModeDatabase.AllModes)
		{
			allMode.Notify_WorldChanged();
		}
	}

	public void SetView(WorldView view)
	{
		this.view = view;
	}

	public void Draw()
	{
		GUI.DrawTextureWithTexCoords(view.screenRect, WorldTexture, view.NormalizedTexViewCoords);
	}
}
