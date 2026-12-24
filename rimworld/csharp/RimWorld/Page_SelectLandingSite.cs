using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Page_SelectLandingSite : Layer
{
	private const float TopAreaHeight = 50f;

	private WorldInterface worldInterface = new WorldInterface();

	private static readonly Vector2 WinSize = new Vector2(1020f, 764f);

	public Page_SelectLandingSite()
	{
		SetCentered(WinSize);
		category = LayerCategory.GameDialog;
		clearNonEditDialogs = true;
		forcePause = true;
		MapInitData.ChooseDecentLandingSite();
	}

	protected override void FillWindow(Rect inRect)
	{
		Text.Font = GameFont.Medium;
		Widgets.Label(new Rect(0f, 0f, 999f, 300f), "SelectLandingSite".Translate());
		Text.Font = GameFont.Small;
		Rect mainRect = new Rect(0f, 50f, inRect.width, inRect.height - 60f - 50f);
		worldInterface.Draw(mainRect);
		DialogUtility.DoNextBackButtons(winRect, "SelectSite".Translate(), TryContinue, delegate
		{
			Find.LayerStack.Add(new Page_SelectWorld());
		});
		if (DialogUtility.DoMiddleButton(winRect, "Advanced".Translate()))
		{
			Find.UIRoot.layers.Add(new Dialog_AdvancedGameConfig());
		}
	}

	private void TryContinue()
	{
		if (!worldInterface.selectedSquare.IsValid)
		{
			Messages.Message("MustSelectLandingSite".Translate(), MessageSound.Reject);
			return;
		}
		WorldSquare worldSquare = Find.World.grid.Get(worldInterface.selectedSquare);
		if (!worldSquare.biome.canLand)
		{
			Messages.Message("CannotLandBiome".Translate(worldSquare.biome.label), MessageSound.Reject);
		}
		else if (!worldSquare.biome.implemented)
		{
			Messages.Message("BiomeNotImplemented".Translate() + ": " + worldSquare.biome.label, MessageSound.Reject);
		}
		else
		{
			MapInitData.mapWorldCoords = worldInterface.selectedSquare;
			Find.LayerStack.Add(new Page_CharMaker());
		}
	}
}
