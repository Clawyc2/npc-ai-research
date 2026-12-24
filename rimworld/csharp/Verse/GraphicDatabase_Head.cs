using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;

namespace Verse;

public class GraphicDatabase_Head
{
	private static List<HeadGraphic> heads = new List<HeadGraphic>();

	private static List<HeadGraphic> desiccatedHeads = new List<HeadGraphic>();

	private static HeadGraphic skull = null;

	private static readonly string[] HeadsFolderPaths = new string[2] { "Things/Pawn/Humanoid/Heads/Male", "Things/Pawn/Humanoid/Heads/Female" };

	private static readonly string SkullPath = "Things/Pawn/Humanoid/Heads/Sexless_Average_Skull";

	public static void Reinit()
	{
		heads.Clear();
	}

	private static void BuildDatabaseIfNecessary()
	{
		if (heads.Count > 0 && skull != null)
		{
			return;
		}
		string[] headsFolderPaths = HeadsFolderPaths;
		foreach (string text in headsFolderPaths)
		{
			foreach (string item in GraphicDatabaseUtility.GraphicNamesInFolder(text))
			{
				foreach (Color standardSkinColor in PawnSkinColors.StandardSkinColors)
				{
					heads.Add(new HeadGraphic(text + "/" + item, standardSkinColor));
				}
				desiccatedHeads.Add(new HeadGraphic(text + "/" + item, PawnGraphics.rottingColor));
			}
		}
		skull = new HeadGraphic(SkullPath, Color.white);
	}

	public static Graphic GetHeadNamed(string graphicPath, Color skinColor)
	{
		BuildDatabaseIfNecessary();
		foreach (HeadGraphic head in heads)
		{
			if (head.graphicPath == graphicPath && head.Color.IndistinguishableFrom(skinColor))
			{
				return head;
			}
		}
		foreach (HeadGraphic desiccatedHead in desiccatedHeads)
		{
			if (desiccatedHead.graphicPath == graphicPath && desiccatedHead.Color.IndistinguishableFrom(skinColor))
			{
				return desiccatedHead;
			}
		}
		Log.Message(string.Concat("Tried to get pawn head at path ", graphicPath, " with color ", skinColor, " that was not found. Defaulting..."));
		return heads.First();
	}

	public static Graphic GetSkull()
	{
		BuildDatabaseIfNecessary();
		return skull;
	}

	public static Graphic GetHeadRandom(Gender gender, Color skinColor, CrownType crownType)
	{
		BuildDatabaseIfNecessary();
		Predicate<HeadGraphic> predicate = delegate(HeadGraphic head)
		{
			if (head.crownType != crownType)
			{
				return false;
			}
			if (head.gender != gender)
			{
				return false;
			}
			return head.Color.IndistinguishableFrom(skinColor) ? true : false;
		};
		int num = 0;
		do
		{
			HeadGraphic headGraphic = heads.RandomListElement();
			if (predicate(headGraphic))
			{
				return headGraphic;
			}
			num++;
		}
		while (num <= 40);
		foreach (HeadGraphic item in heads.InRandomOrder())
		{
			if (predicate(item))
			{
				return item;
			}
		}
		Log.Error(string.Concat("Failed to find head for gender=", gender, " with skinColor=", skinColor, ". Defaulting..."));
		return heads.First();
	}
}
