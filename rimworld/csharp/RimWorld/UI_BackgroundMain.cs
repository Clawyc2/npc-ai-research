using UnityEngine;
using Verse;

namespace RimWorld;

public class UI_BackgroundMain : UI_MenuBackground
{
	private static readonly Texture2D BGPlanet = ContentFinder<Texture2D>.Get("UI/HeroArt/BGPlanet");

	private static readonly Vector2 BGPlanetSize = new Vector2(2048f, 1280f);

	public override void PageOnGUI()
	{
		bool flag = true;
		float num = Screen.width;
		float num2 = Screen.height;
		Vector2 bGPlanetSize = BGPlanetSize;
		float x = bGPlanetSize.x;
		Vector2 bGPlanetSize2 = BGPlanetSize;
		if (num > num2 * (x / bGPlanetSize2.y))
		{
			flag = false;
		}
		Rect position;
		if (flag)
		{
			float height = Screen.height;
			float num3 = Screen.height;
			Vector2 bGPlanetSize3 = BGPlanetSize;
			float x2 = bGPlanetSize3.x;
			Vector2 bGPlanetSize4 = BGPlanetSize;
			float num4 = num3 * (x2 / bGPlanetSize4.y);
			position = new Rect((float)(Screen.width / 2) - num4 / 2f, 0f, num4, height);
		}
		else
		{
			float num5 = Screen.width;
			float num6 = Screen.width;
			Vector2 bGPlanetSize5 = BGPlanetSize;
			float y = bGPlanetSize5.y;
			Vector2 bGPlanetSize6 = BGPlanetSize;
			float height2 = num6 * (y / bGPlanetSize6.x);
			position = new Rect((float)(Screen.width / 2) - num5 / 2f, 0f, num5, height2);
		}
		GUI.DrawTexture(position, BGPlanet, ScaleMode.ScaleToFit);
	}
}
