using System;
using System.Reflection;
using Verse;

namespace RimWorld;

public static class DefOfHelper
{
	public static void RebindDefsAllTypes()
	{
		Type[] types = Assembly.GetExecutingAssembly().GetTypes();
		foreach (Type type in types)
		{
			type.GetMethod("RebindDefs")?.Invoke(null, null);
		}
	}

	public static void BindDefsFor<T>(Type type) where T : Def, new()
	{
		FieldInfo[] fields = type.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (typeof(T) == typeof(SoundDef))
			{
				fieldInfo.SetValue(null, SoundDef.Named(fieldInfo.Name));
			}
			else
			{
				fieldInfo.SetValue(null, DefDatabase<T>.GetNamed(fieldInfo.Name));
			}
		}
	}
}
