using System;
using System.Reflection;

namespace Verse;

public static class GenGeneric
{
	public const BindingFlags BindingFlagsAll = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

	private static MethodInfo MethodOnGenericType(Type genericBase, Type genericParam, string methodName)
	{
		Type type = genericBase.MakeGenericType(genericParam);
		return type.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
	}

	public static object InvokeStaticMethodOnGenericType(Type genericBase, Type genericParam, string methodName, object param1)
	{
		return MethodOnGenericType(genericBase, genericParam, methodName).Invoke(null, new object[1] { param1 });
	}

	public static object InvokeStaticMethodOnGenericType(Type genericBase, Type genericParam, string methodName)
	{
		return MethodOnGenericType(genericBase, genericParam, methodName).Invoke(null, null);
	}

	public static object InvokeStaticGenericMethod(Type baseClass, Type genericParam, string methodName)
	{
		return baseClass.GetMethod(methodName).MakeGenericMethod(genericParam).Invoke(null, null);
	}

	public static object InvokeStaticGenericMethod(Type baseClass, Type genericParam, string methodName, object param1)
	{
		return baseClass.GetMethod(methodName).MakeGenericMethod(genericParam).Invoke(null, new object[1] { param1 });
	}

	public static bool HasGenericDefinition(this Type type, Type Def)
	{
		return type.GetTypeWithGenericDefinition(Def) != null;
	}

	public static Type GetTypeWithGenericDefinition(this Type type, Type Def)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (Def == null)
		{
			throw new ArgumentNullException("Def");
		}
		if (!Def.IsGenericTypeDefinition)
		{
			throw new ArgumentException("The Def needs to be a GenericTypeDefinition", "Def");
		}
		if (Def.IsInterface)
		{
			Type[] interfaces = type.GetInterfaces();
			foreach (Type type2 in interfaces)
			{
				if (type2.IsGenericType && type2.GetGenericTypeDefinition() == Def)
				{
					return type2;
				}
			}
		}
		for (Type type3 = type; type3 != null; type3 = type3.BaseType)
		{
			if (type3.IsGenericType && type3.GetGenericTypeDefinition() == Def)
			{
				return type3;
			}
		}
		return null;
	}
}
