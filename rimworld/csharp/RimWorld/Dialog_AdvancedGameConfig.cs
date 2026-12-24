using UnityEngine;
using Verse;

namespace RimWorld;

public class Dialog_AdvancedGameConfig : Layer
{
	private const float ColumnWidth = 200f;

	private static readonly Vector2 WinSize = new Vector2(700f, 500f);

	private static readonly int[] MapSizes = new int[8] { 200, 225, 250, 275, 300, 325, 350, 400 };

	public Dialog_AdvancedGameConfig()
	{
		category = LayerCategory.GameDialog;
		absorbAllInput = true;
		doCloseButton = true;
		closeOnEscapeKey = true;
		forcePause = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		SetCentered(WinSize);
		Listing_Standard listing_Standard = new Listing_Standard(inRect.AtZero());
		listing_Standard.DoLabel("MapSize".Translate());
		int[] mapSizes = MapSizes;
		foreach (int num in mapSizes)
		{
			switch (num)
			{
			case 200:
				listing_Standard.DoLabel("MapSizeSmall".Translate());
				break;
			case 250:
				listing_Standard.DoLabel("MapSizeMedium".Translate());
				break;
			case 300:
				listing_Standard.DoLabel("MapSizeLarge".Translate());
				break;
			case 350:
				listing_Standard.DoLabel("MapSizeExtreme".Translate());
				break;
			}
			string label = "MapSizeDesc".Translate(num, num * num);
			if (listing_Standard.DoRadioButton(label, MapInitData.mapSize == num))
			{
				MapInitData.mapSize = num;
			}
		}
		listing_Standard.NewColumn();
		if (MapInitData.mapSize > 250)
		{
			listing_Standard.DoLabel("MapSizePerformanceWarning".Translate());
		}
		listing_Standard.End();
	}
}
