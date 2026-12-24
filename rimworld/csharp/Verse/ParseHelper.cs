using System;
using System.Linq;
using System.Reflection;
using RimWorld;
using UnityEngine;
using VerseBase;

namespace Verse;

public static class ParseHelper
{
	public static object FromString(string str, Type itemType)
	{
		try
		{
			if (itemType == typeof(string))
			{
				str = str.Replace("\\n", "\n");
				return str;
			}
			if (itemType == typeof(int))
			{
				return Convert.ToInt32(str);
			}
			if (itemType == typeof(long))
			{
				return Convert.ToInt64(str);
			}
			if (itemType == typeof(float))
			{
				return Convert.ToSingle(str);
			}
			if (itemType == typeof(double))
			{
				return Convert.ToDouble(str);
			}
			if (itemType == typeof(bool))
			{
				return Convert.ToBoolean(str);
			}
			if (itemType == typeof(FloatRange))
			{
				float num = Convert.ToSingle(str);
				return new FloatRange(num, num);
			}
			if (itemType == typeof(IntRange))
			{
				int num2 = Convert.ToInt32(str);
				return new IntRange(num2, num2);
			}
			if (itemType.IsEnum)
			{
				try
				{
					return Enum.Parse(itemType, str);
				}
				catch (ArgumentException innerException)
				{
					string text = string.Concat("'", str, "' is not a valid value for ", itemType, ". Valid values are: \n");
					text += GenText.StringFromEnumerable(Enum.GetValues(itemType));
					ArgumentException ex = new ArgumentException(text, innerException);
					throw ex;
				}
			}
			if (itemType == typeof(Type))
			{
				Type typeInAnyAssembly = GenTypes.GetTypeInAnyAssembly(str);
				if (typeInAnyAssembly == null)
				{
					Log.Error("Could not find a type named " + str);
				}
				return typeInAnyAssembly;
			}
			if (itemType == typeof(ThoughtPredicate))
			{
				string[] array = str.Split('.');
				string methodName2 = array[array.Length - 1];
				string empty = string.Empty;
				empty = ((array.Length != 3) ? array[0] : (array[0] + "." + array[1]));
				Type typeInAnyAssembly2 = GenTypes.GetTypeInAnyAssembly(empty);
				MethodInfo method = typeInAnyAssembly2.GetMethods().First((MethodInfo m) => m.Name == methodName2);
				return (ThoughtPredicate)Delegate.CreateDelegate(typeof(ThoughtPredicate), method);
			}
			if (itemType == typeof(Action))
			{
				string[] array2 = str.Split('.');
				string methodName = array2[array2.Length - 1];
				string empty2 = string.Empty;
				empty2 = ((array2.Length != 3) ? array2[0] : (array2[0] + "." + array2[1]));
				Type typeInAnyAssembly3 = GenTypes.GetTypeInAnyAssembly(empty2);
				MethodInfo method2 = typeInAnyAssembly3.GetMethods().First((MethodInfo m) => m.Name == methodName);
				return (Action)Delegate.CreateDelegate(typeof(Action), method2);
			}
			if (itemType == typeof(Color))
			{
				str = str.TrimStart('(', 'R', 'G', 'B', 'A');
				str = str.TrimEnd(')');
				string[] array3 = str.Split(',');
				Color white = Color.white;
				white.r = (float)FromString(array3[0], typeof(float));
				white.g = (float)FromString(array3[1], typeof(float));
				white.b = (float)FromString(array3[2], typeof(float));
				if (array3.Length == 4)
				{
					white.a = (float)FromString(array3[3], typeof(float));
				}
				else
				{
					white.a = 1f;
				}
				return white;
			}
			if (itemType == typeof(ColorInt))
			{
				str = str.TrimStart('(', 'R', 'G', 'B', 'A');
				str = str.TrimEnd(')');
				string[] array4 = str.Split(',');
				ColorInt colorInt = new ColorInt(255, 255, 255, 255);
				colorInt.r = (int)FromString(array4[0], typeof(int));
				colorInt.g = (int)FromString(array4[1], typeof(int));
				colorInt.b = (int)FromString(array4[2], typeof(int));
				if (array4.Length == 4)
				{
					colorInt.a = (int)FromString(array4[3], typeof(int));
				}
				else
				{
					colorInt.a = 255;
				}
				return colorInt;
			}
			if (itemType == typeof(Vector3))
			{
				return FromStringVector3(str);
			}
			if (itemType == typeof(Vector2))
			{
				return FromStringVector2(str);
			}
			if (itemType == typeof(Material))
			{
				return MaterialPool.MatFrom(str);
			}
			if (itemType == typeof(Texture2D))
			{
				return ContentFinder<Texture2D>.Get(str);
			}
			if (itemType == typeof(IntVec2))
			{
				return IntVec2.FromString(str);
			}
			if (itemType == typeof(IntVec3))
			{
				return IntVec3.FromString(str);
			}
			if (itemType == typeof(IntRot))
			{
				return IntRot.FromString(str);
			}
			throw new ArgumentException("Trying to parse to undefined data type " + itemType.Name + ". Content is '" + str + "'.");
		}
		catch (Exception innerException2)
		{
			ArgumentException ex2 = new ArgumentException(string.Concat("Exception parsing ", itemType, " from \"", str, "\""), innerException2);
			throw ex2;
		}
	}

	private static Vector3 FromStringVector3(string Str)
	{
		Str = Str.TrimStart('(');
		Str = Str.TrimEnd(')');
		string[] array = Str.Split(',');
		float x = Convert.ToSingle(array[0]);
		float y = Convert.ToSingle(array[1]);
		float z = Convert.ToSingle(array[2]);
		return new Vector3(x, y, z);
	}

	private static Vector2 FromStringVector2(string Str)
	{
		Str = Str.TrimStart('(');
		Str = Str.TrimEnd(')');
		string[] array = Str.Split(',');
		float x = Convert.ToSingle(array[0]);
		float y = Convert.ToSingle(array[1]);
		return new Vector2(x, y);
	}
}
