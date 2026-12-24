using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Verse;

public static class GenText
{
	private const int SaveNameMaxLength = 28;

	public static string Possessive(this Pawn p)
	{
		if (p.gender == Gender.Male)
		{
			return "Prohis".Translate();
		}
		return "Proher".Translate();
	}

	public static string PossessiveCap(this Pawn p)
	{
		if (p.gender == Gender.Male)
		{
			return "ProhisCap".Translate();
		}
		return "ProherCap".Translate();
	}

	public static string ProObj(this Pawn p)
	{
		if (p.gender == Gender.Male)
		{
			return "ProhimObj".Translate();
		}
		return "ProherObj".Translate();
	}

	public static string ProObjCap(this Pawn p)
	{
		if (p.gender == Gender.Male)
		{
			return "ProhimObjCap".Translate();
		}
		return "ProherObjCap".Translate();
	}

	public static string ProSubj(this Pawn p)
	{
		if (p.gender == Gender.Male)
		{
			return "Prohe".Translate();
		}
		return "Proshe".Translate();
	}

	public static string ProSubjCap(this Pawn p)
	{
		if (p.gender == Gender.Male)
		{
			return "ProheCap".Translate();
		}
		return "ProsheCap".Translate();
	}

	public static string TextAdjustedFor(Pawn p, string baseText)
	{
		return baseText.Replace("NAME", p.Nickname).Replace("HISCAP", p.PossessiveCap()).Replace("HIMCAP", p.ProObjCap())
			.Replace("HECAP", p.ProSubjCap())
			.Replace("HIS", p.Possessive())
			.Replace("HIM", p.ProObj())
			.Replace("HE", p.ProSubj());
	}

	public static string ReplaceFirst(this string source, string key, string replacement)
	{
		int num = source.IndexOf(key);
		if (num < 0)
		{
			return source;
		}
		return source.Substring(0, num) + replacement + source.Substring(num + key.Length);
	}

	public static int StableStringHash(string str)
	{
		if (str == null)
		{
			return 0;
		}
		int num = 23;
		int length = str.Length;
		for (int i = 0; i < length; i++)
		{
			num = num * 31 + str[i];
		}
		return num;
	}

	public static string StringFromEnumerable(IEnumerable list)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (object item in list)
		{
			stringBuilder.Append("\n• " + item.ToString());
		}
		return stringBuilder.ToString();
	}

	public static IEnumerable<string> LinesFromString(string text)
	{
		string[] lineSeparators = new string[2] { "\r\n", "\n" };
		string[] array = text.Split(lineSeparators, StringSplitOptions.RemoveEmptyEntries);
		foreach (string str in array)
		{
			string doneStr2 = str.Trim();
			if (!doneStr2.StartsWith("//"))
			{
				doneStr2 = doneStr2.Split(new string[1] { "//" }, StringSplitOptions.None)[0];
				if (doneStr2.Length != 0)
				{
					yield return doneStr2;
				}
			}
		}
	}

	public static bool IsValidFilename(string str)
	{
		if (str.Length > 28)
		{
			return false;
		}
		string str2 = new string(Path.GetInvalidFileNameChars());
		Regex regex = new Regex("[" + Regex.Escape(str2) + "]");
		return !regex.IsMatch(str);
	}

	public static string AsPercent(float pct)
	{
		return Mathf.RoundToInt(100f * pct) + "%";
	}

	public static bool NullOrEmpty(this string str)
	{
		return string.IsNullOrEmpty(str);
	}

	public static string SplitCamelCase(string Str)
	{
		return Regex.Replace(Str, "(?<a>(?<!^)((?:[A-Z][a-z])|(?:(?<!^[A-Z]+)[A-Z0-9]+(?:(?=[A-Z][a-z])|$))|(?:[0-9]+)))", " ${a}");
	}

	public static string CapitalizedNoSpaces(string s)
	{
		string[] array = s.Split(' ');
		StringBuilder stringBuilder = new StringBuilder();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.Length > 0)
			{
				stringBuilder.Append(char.ToUpper(text[0]));
			}
			if (text.Length > 1)
			{
				stringBuilder.Append(text.Substring(1));
			}
		}
		return stringBuilder.ToString();
	}

	public static bool EqualsIgnoreCase(this string A, string B)
	{
		return string.Compare(A, B, ignoreCase: true) == 0;
	}

	public static string WithoutByteOrderMark(this string str)
	{
		return str.Trim().Trim('\ufeff');
	}

	public static bool NamesOverlap(string A, string B)
	{
		A = A.ToLower();
		B = B.ToLower();
		string[] array = A.Split(' ');
		string[] source = B.Split(' ');
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (TitleCaseHelper.IsUppercaseTitleWord(text) && source.Contains(text))
			{
				return true;
			}
		}
		return false;
	}

	public static string CapitalizeFirst(this string str)
	{
		if (str.NullOrEmpty())
		{
			return str;
		}
		if (str.Length == 1)
		{
			return str.ToUpper();
		}
		return str[0].ToString().ToUpper() + str.Substring(1);
	}

	public static string ToNewsCase(string str)
	{
		string[] array = str.Split(' ');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			if (text.Length >= 2)
			{
				if (i == 0)
				{
					array[i] = text[0].ToString().ToUpper() + text.Substring(1);
				}
				else
				{
					array[i] = text.ToLower();
				}
			}
		}
		return string.Join(" ", array);
	}

	public static string ToTitleCaseSmart(string str)
	{
		string[] array = str.Split(' ');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			if (i == 0 || i == array.Length - 1 || TitleCaseHelper.IsUppercaseTitleWord(text))
			{
				string text2 = text[0].ToString().ToUpper();
				string text3 = text.Substring(1);
				array[i] = text2 + text3;
			}
		}
		return string.Join(" ", array);
	}

	public static string ToCommaList(IEnumerable<string> items)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = null;
		string text2 = null;
		int num = 0;
		foreach (string item in items)
		{
			if (!item.NullOrEmpty())
			{
				if (text2 == null)
				{
					text2 = item;
				}
				if (text != null)
				{
					stringBuilder.Append(text + ", ");
				}
				text = item;
				num++;
			}
		}
		switch (num)
		{
		case 0:
			return "NoneLower".Translate();
		case 1:
			return text;
		case 2:
			return text2 + " " + "AndLower".Translate() + " " + text;
		default:
			stringBuilder.Append("AndLower".Translate() + " " + text);
			return stringBuilder.ToString();
		}
	}

	public static string ToCamelCase(string str)
	{
		str = ToTitleCaseSmart(str);
		return str.Replace(" ", null);
	}

	public static string ToStringByStyle(this float f, ToStringStyle style)
	{
		switch (style)
		{
		case ToStringStyle.FloatZero:
			return f.ToString("F0");
		case ToStringStyle.Percent:
			return f.ToStringPercent();
		case ToStringStyle.PercentPlusMinus:
		{
			string text = f.ToStringPercent();
			if (f > 0f)
			{
				return "+" + text;
			}
			return text;
		}
		case ToStringStyle.Temperature:
			return f.ToStringTemperatire();
		default:
			Log.Error("Unknown ToStringStyle " + style);
			return f.ToString();
		}
	}

	public static string ToStringTwoDigits(this Vector2 v)
	{
		return "(" + v.x.ToString("#####0.00") + ", " + v.y.ToString("#####0.00") + ")";
	}

	public static string ToStringPercent(this float f)
	{
		return (f * 100f).ToString("F0") + "%";
	}

	public static string ToStringTemperatire(this float f)
	{
		return f.ToString("F2") + "°C";
	}
}
