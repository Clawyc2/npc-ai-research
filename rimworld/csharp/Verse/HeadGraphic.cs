using System;
using System.IO;
using UnityEngine;
using VerseBase;

namespace Verse;

public class HeadGraphic : Graphic
{
	public Gender gender;

	public CrownType crownType;

	public HeadGraphic(string graphicPath, Color color)
		: base(graphicPath, color, MatBases.CutoutRecolor)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(graphicPath);
		string[] array = fileNameWithoutExtension.Split('_');
		try
		{
			crownType = (CrownType)(int)ParseHelper.FromString(array[array.Length - 2], typeof(CrownType));
			gender = (Gender)(int)ParseHelper.FromString(array[array.Length - 3], typeof(Gender));
		}
		catch (Exception ex)
		{
			Log.Error("Parse error with head graphic at " + graphicPath + ": " + ex.Message);
			crownType = CrownType.Undefined;
			gender = Gender.Sexless;
		}
	}
}
