using System;
using System.Reflection;

namespace Verse;

public class ResearchMod
{
	private Action specialAction;

	private string targetDefTypeName;

	private string targetDefName;

	private string targetFieldName;

	private int targetValInt;

	private float targetValFloat;

	private string targetValString;

	public void Apply()
	{
		if (specialAction != null)
		{
			specialAction();
			return;
		}
		Type typeInAnyAssembly = GenTypes.GetTypeInAnyAssembly(targetDefTypeName);
		Def obj = (Def)GenGeneric.InvokeStaticMethodOnGenericType(typeof(DefDatabase<>), typeInAnyAssembly, "GetNamed", targetDefName);
		FieldInfo field = typeInAnyAssembly.GetField(targetFieldName);
		if (field.FieldType == typeof(int))
		{
			field.SetValue(obj, targetValInt);
		}
		if (field.FieldType == typeof(float))
		{
			field.SetValue(obj, targetValFloat);
		}
		if (field.FieldType == typeof(string))
		{
			field.SetValue(obj, targetValString);
		}
	}
}
