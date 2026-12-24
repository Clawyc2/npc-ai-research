using System.Collections.Generic;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Page_CreateWorldParams : Layer
{
	private const float TopAreaHeight = 50f;

	private const float WorldAspectRatio = 0.75f;

	private static readonly Vector2 WinSize = new Vector2(1020f, 764f);

	private static readonly int[] WorldSizes = new int[6] { 150, 200, 250, 300, 350, 400 };

	public Page_CreateWorldParams()
	{
		SetCentered(WinSize);
		category = LayerCategory.GameDialog;
		clearNonEditDialogs = true;
		forcePause = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		Text.Font = GameFont.Medium;
		Widgets.Label(new Rect(0f, 0f, 999f, 300f), "CreateWorld".Translate());
		Rect position = new Rect(0f, 50f, inRect.width, inRect.height - 60f - 50f);
		GUI.BeginGroup(position);
		Text.Font = GameFont.Small;
		float num = 0f;
		Rect butRect = new Rect(200f, num, 200f, 30f);
		if (Widgets.TextButton(butRect, "Reset".Translate()))
		{
			WorldGenerationData.Reset();
		}
		num += 40f;
		Widgets.Label(new Rect(0f, num, 200f, 30f), "WorldSeed".Translate());
		Rect rect = new Rect(200f, num, 200f, 30f);
		WorldGenerationData.seedString = Widgets.TextField(rect, WorldGenerationData.seedString);
		num += 40f;
		Rect butRect2 = new Rect(200f, num, 200f, 30f);
		if (Widgets.TextButton(butRect2, "RandomizeSeed".Translate()))
		{
			WorldGenerationData.seedString = WorldGenerationData.RandomSeedString();
		}
		num += 40f;
		Widgets.Label(new Rect(0f, num, 200f, 30f), "WorldSize".Translate());
		Rect butRect3 = new Rect(200f, num, 200f, 30f);
		if (Widgets.TextButton(butRect3, WorldGenerationData.size.ToStringCross()))
		{
			List<FloatMenuOption> list = new List<FloatMenuOption>();
			int[] worldSizes = WorldSizes;
			foreach (int num2 in worldSizes)
			{
				IntVec2 sz = new IntVec2(num2, Mathf.RoundToInt((float)num2 * 0.75f));
				FloatMenuOption item = new FloatMenuOption(sz.ToStringCross(), delegate
				{
					WorldGenerationData.size = sz;
				});
				list.Add(item);
			}
			Find.LayerStack.Add(new Layer_FloatMenu(list));
		}
		num += 40f;
		GUI.EndGroup();
		DialogUtility.DoNextBackButtons(winRect, "WorldGenerate".Translate(), GenerateAndReview, delegate
		{
			Find.LayerStack.Add(new Page_MainMenu());
		});
	}

	private void GenerateAndReview()
	{
		WorldGenerator.GenerateWorld();
		Find.LayerStack.Add(new Page_CreateWorldReview());
	}
}
