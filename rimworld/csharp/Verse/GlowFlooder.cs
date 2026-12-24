using System;
using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public static class GlowFlooder
{
	private struct GlowFloodCell
	{
		public int intDist;

		public uint status;
	}

	private class CompareGlowFlooderLightSquares : IComparer<int>
	{
		private GlowFloodCell[] grid;

		public CompareGlowFlooderLightSquares(GlowFloodCell[] grid)
		{
			this.grid = grid;
		}

		public int Compare(int a, int b)
		{
			if (grid[a].intDist > grid[b].intDist)
			{
				return 1;
			}
			if (grid[a].intDist < grid[b].intDist)
			{
				return -1;
			}
			return 0;
		}
	}

	private static GlowFloodCell[] calcGrid;

	private static FastPriorityQueue<int> openSet;

	private static uint unseenVal = 0u;

	private static uint openVal = 1u;

	private static uint finalizedVal = 2u;

	private static int mapSizePowTwo;

	private static ushort gridSizeX;

	private static ushort gridSizeY;

	private static ushort gridSizeXMinus1;

	private static ushort gridSizeZLog2;

	private static CompGlower glower;

	private static float attenLinearSlope;

	private static int finalIdx;

	private static Color32[] glowGrid;

	private static sbyte[,] Directions = new sbyte[8, 2]
	{
		{ 0, -1 },
		{ 1, 0 },
		{ 0, 1 },
		{ -1, 0 },
		{ 1, -1 },
		{ 1, 1 },
		{ -1, 1 },
		{ -1, -1 }
	};

	public static void Reinit()
	{
		calcGrid = null;
	}

	private static void InitializeWorkingData()
	{
		mapSizePowTwo = Find.Map.info.PowerOfTwoOverMapSize;
		gridSizeX = (ushort)mapSizePowTwo;
		gridSizeY = (ushort)mapSizePowTwo;
		gridSizeXMinus1 = (ushort)(gridSizeX - 1);
		gridSizeZLog2 = (ushort)Math.Log((int)gridSizeY, 2.0);
		if (calcGrid == null || calcGrid.Length != gridSizeX * gridSizeY)
		{
			calcGrid = new GlowFloodCell[gridSizeX * gridSizeY];
		}
		openSet = new FastPriorityQueue<int>(new CompareGlowFlooderLightSquares(calcGrid));
	}

	public static void AddFloodGlowFor(CompGlower theGlower)
	{
		if (calcGrid == null)
		{
			InitializeWorkingData();
		}
		glowGrid = Find.GlowGrid.glowGrid;
		glower = theGlower;
		Thing[] buildingGrid = Find.BuildingGrid.buildingGrid;
		unseenVal += 3u;
		openVal += 3u;
		finalizedVal += 3u;
		IntVec3 position = glower.parent.Position;
		attenLinearSlope = -1f / glower.def.glowRadius;
		int num = Mathf.RoundToInt(glower.def.glowRadius * 100f);
		IntVec3 intVec = default(IntVec3);
		IntVec3 intVec2 = default(IntVec3);
		int num2 = 0;
		openSet.Clear();
		int num3 = (position.z << (int)gridSizeZLog2) + position.x;
		calcGrid[num3].intDist = 100;
		openSet.Push(num3);
		while (openSet.Count != 0)
		{
			int num4 = openSet.Pop();
			intVec.x = (ushort)(num4 & gridSizeXMinus1);
			intVec.z = (ushort)(num4 >> (int)gridSizeZLog2);
			calcGrid[num4].status = finalizedVal;
			SetGlowGridFromDist(intVec);
			if (Debug.isDebugBuild && DebugDrawSettings.reportGlow)
			{
				Find.DebugDrawer.FlashCell(intVec, num2.ToString(), num2 / 3);
				num2++;
			}
			for (int i = 0; i < 8; i++)
			{
				intVec2.x = (ushort)(intVec.x + Directions[i, 0]);
				intVec2.z = (ushort)(intVec.z + Directions[i, 1]);
				int num5 = (intVec2.z << (int)gridSizeZLog2) + intVec2.x;
				if (!intVec2.InBounds() || calcGrid[num5].status == finalizedVal)
				{
					continue;
				}
				Thing thing = buildingGrid[CellIndices.CellToIndex(intVec2)];
				if (thing != null && thing.def.blockLight)
				{
					continue;
				}
				int num6 = ((i >= 4) ? 141 : 100);
				int num7 = calcGrid[num4].intDist + num6;
				if (num7 <= num && calcGrid[num5].status != finalizedVal)
				{
					if (calcGrid[num5].status <= unseenVal)
					{
						calcGrid[num5].intDist = 999999;
						calcGrid[num5].status = openVal;
					}
					if (num7 < calcGrid[num5].intDist)
					{
						calcGrid[num5].intDist = num7;
						calcGrid[num5].status = openVal;
						openSet.Push(num5);
					}
				}
			}
		}
	}

	private static void SetGlowGridFromDist(IntVec3 c)
	{
		finalIdx = (c.z << (int)gridSizeZLog2) + c.x;
		float num = (float)calcGrid[finalIdx].intDist / 100f;
		ColorInt colorInt = default(ColorInt);
		if (num <= glower.def.glowRadius)
		{
			float to = 1f / (num * num);
			float from = 1f + attenLinearSlope * num;
			float num2 = Mathf.Lerp(from, to, 0.4f);
			colorInt = glower.def.glowColor * num2;
		}
		if (colorInt.r > 0 || colorInt.g > 0 || colorInt.b > 0)
		{
			colorInt.ClampToNonNegative();
			int num3 = CellIndices.CellToIndex(c);
			ColorInt colorInt2 = glowGrid[num3].AsColorInt();
			colorInt2 += colorInt;
			if (num < glower.def.overlightRadius)
			{
				colorInt2.a = 1;
			}
			Color32 toColor = colorInt2.ToColor32;
			glowGrid[num3] = toColor;
		}
	}
}
