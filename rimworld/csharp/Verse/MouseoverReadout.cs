using System.Collections.Generic;
using UnityEngine;

namespace Verse;

internal class MouseoverReadout
{
	private const float YInterval = 22f;

	private TerrainDef cachedTerrain;

	private string cachedTerrainString;

	private static readonly Vector2 BotLeft = new Vector2(15f, 65f);

	public void MouseoverReadoutOnGUI()
	{
		if (Find.UIMapRoot.mainTabsRoot.openTab != Find.UIMapRoot.mainTabsRoot.tabInspect || Find.Selector.NumSelected > 0 || Find.LayerStack.HasOpenGameDialog)
		{
			return;
		}
		Text.Font = GameFont.Small;
		GUI.color = new Color(1f, 1f, 1f, 0.8f);
		IntVec3 intVec = Gen.MouseWorldCell();
		if (!intVec.InBounds())
		{
			return;
		}
		float num = 0f;
		Rect rect;
		if (intVec.Fogged())
		{
			Vector2 botLeft = BotLeft;
			float x = botLeft.x;
			float num2 = Screen.height;
			Vector2 botLeft2 = BotLeft;
			rect = new Rect(x, num2 - botLeft2.y - num, 999f, 999f);
			Widgets.Label(rect, "Undiscovered".Translate());
			return;
		}
		Vector2 botLeft3 = BotLeft;
		float x2 = botLeft3.x;
		float num3 = Screen.height;
		Vector2 botLeft4 = BotLeft;
		rect = new Rect(x2, num3 - botLeft4.y - num, 999f, 999f);
		Widgets.Label(rect, Find.GlowGrid.PsychGlowAt(intVec).HumanName());
		num += 22f;
		Vector2 botLeft5 = BotLeft;
		float x3 = botLeft5.x;
		float num4 = Screen.height;
		Vector2 botLeft6 = BotLeft;
		rect = new Rect(x3, num4 - botLeft6.y - num, 999f, 999f);
		TerrainDef terrain = intVec.GetTerrain();
		if (terrain != cachedTerrain)
		{
			cachedTerrainString = terrain.label + " (" + "WalkSpeed".Translate(SpeedPercentStringOn(terrain)) + ")";
			cachedTerrain = terrain;
		}
		Widgets.Label(rect, cachedTerrainString);
		num += 22f;
		Zone zone = intVec.GetZone();
		if (zone != null)
		{
			Vector2 botLeft7 = BotLeft;
			float x4 = botLeft7.x;
			float num5 = Screen.height;
			Vector2 botLeft8 = BotLeft;
			rect = new Rect(x4, num5 - botLeft8.y - num, 999f, 999f);
			string zoneName = zone.zoneName;
			Widgets.Label(rect, zoneName);
			num += 22f;
		}
		List<Thing> list = Find.ThingGrid.ThingsListAt(intVec);
		for (int i = 0; i < list.Count; i++)
		{
			Thing thing = list[i];
			if (thing.def.category != EntityCategory.Mote)
			{
				Vector2 botLeft9 = BotLeft;
				float x5 = botLeft9.x;
				float num6 = Screen.height;
				Vector2 botLeft10 = BotLeft;
				rect = new Rect(x5, num6 - botLeft10.y - num, 999f, 999f);
				string labelMouseover = thing.LabelMouseover;
				Widgets.Label(rect, labelMouseover);
				num += 22f;
			}
		}
		RoofDef roof = intVec.GetRoof();
		if (roof != null)
		{
			Vector2 botLeft11 = BotLeft;
			float x6 = botLeft11.x;
			float num7 = Screen.height;
			Vector2 botLeft12 = BotLeft;
			rect = new Rect(x6, num7 - botLeft12.y - num, 999f, 999f);
			Widgets.Label(rect, roof.label);
			num += 22f;
		}
		GUI.color = Color.white;
	}

	private string SpeedPercentStringOn(EntityDef def)
	{
		float f = 13f / ((float)def.pathCost + 13f) * 100f;
		return Mathf.RoundToInt(f).ToString("##0") + "%";
	}
}
