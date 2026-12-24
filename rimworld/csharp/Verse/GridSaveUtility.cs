using System;
using System.Collections.Generic;
using System.Text;

namespace Verse;

public static class GridSaveUtility
{
	public struct LoadedGridShort
	{
		public ushort val;

		public IntVec3 pos;
	}

	private const int NewlineInterval = 100;

	public static void ExposeBoolGrid(ref bool[] grid, string label)
	{
		string value = string.Empty;
		int num = (int)Math.Ceiling((float)(Find.Map.Size.x * Find.Map.Size.z) / 6f);
		byte[] array = new byte[num];
		if (Scribe.mode == LoadSaveMode.Saving)
		{
			int num2 = 0;
			byte b = 1;
			foreach (int item in CellIndices.AllCellIndicesOnMap)
			{
				if (grid[item])
				{
					array[num2] |= b;
				}
				b *= 2;
				if (b > 32)
				{
					b = 1;
					num2++;
				}
			}
			value = Convert.ToBase64String(array);
			value = AddLineBreaksTo(value);
		}
		Scribe_Values.LookValue(ref value, label);
		if (Scribe.mode != LoadSaveMode.LoadingVars)
		{
			return;
		}
		value.Replace("\n", string.Empty);
		array = Convert.FromBase64String(value);
		int num3 = 0;
		byte b2 = 1;
		foreach (int item2 in CellIndices.AllCellIndicesOnMap)
		{
			if (grid == null)
			{
				grid = new bool[CellIndices.NumGridCells];
			}
			grid[item2] = (array[num3] & b2) != 0;
			b2 *= 2;
			if (b2 > 32)
			{
				b2 = 1;
				num3++;
			}
		}
	}

	public static string CompressedStringForShortGrid(Func<IntVec3, ushort> shortGetter)
	{
		int numCells = Find.Map.info.NumCells;
		byte[] array = new byte[numCells * 2];
		IntVec3 arg = new IntVec3(0, 0, 0);
		int num = 0;
		while (true)
		{
			ushort num2 = shortGetter(arg);
			byte b = (byte)(num2 % 256);
			byte b2 = (byte)(num2 / 256);
			array[num] = b;
			array[num + 1] = b2;
			num += 2;
			arg.x++;
			if (arg.x >= Find.Map.Size.x)
			{
				arg.x = 0;
				arg.z++;
				if (arg.z >= Find.Map.Size.z)
				{
					break;
				}
			}
		}
		string compressedString = Convert.ToBase64String(array);
		return AddLineBreaksTo(compressedString);
	}

	public static IEnumerable<LoadedGridShort> LoadedUShortGrid(string compressedString)
	{
		compressedString.Replace("\n", string.Empty);
		byte[] byteGrid = Convert.FromBase64String(compressedString);
		IntVec3 curSq = new IntVec3(0, 0, 0);
		int byteInd = 0;
		while (true)
		{
			LoadedGridShort loadedElement = new LoadedGridShort
			{
				pos = curSq,
				val = (ushort)(byteGrid[byteInd] + byteGrid[byteInd + 1] * 256)
			};
			byteInd += 2;
			yield return loadedElement;
			curSq.x++;
			if (curSq.x >= Find.Map.Size.x)
			{
				curSq.x = 0;
				curSq.z++;
				if (curSq.z >= Find.Map.Size.z)
				{
					break;
				}
			}
		}
	}

	public static string AddLineBreaksTo(string compressedString)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine();
		for (int i = 0; i < compressedString.Length; i++)
		{
			stringBuilder.Append(compressedString[i]);
			if (i % 100 == 0)
			{
				stringBuilder.AppendLine();
			}
		}
		stringBuilder.AppendLine();
		return stringBuilder.ToString();
	}
}
