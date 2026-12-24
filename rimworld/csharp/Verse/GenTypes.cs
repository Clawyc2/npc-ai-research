using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Verse;

public static class GenTypes
{
	public static readonly List<string> IgnoredNamespaceNames = new List<string> { "RimWorld", "Verse", "Verse.AI", "Verse.Sound" };

	private static IEnumerable<Assembly> AllActiveAssemblies
	{
		get
		{
			yield return Assembly.GetExecutingAssembly();
			foreach (Mod mod in LoadedModManager.LoadedMods)
			{
				for (int i = 0; i < mod.assemblies.loadedAssemblies.Count; i++)
				{
					yield return mod.assemblies.loadedAssemblies[i];
				}
			}
		}
	}

	public static IEnumerable<Type> AllSubclasses(this Type baseType)
	{
		foreach (Assembly assembly in AllActiveAssemblies)
		{
			Type[] assemblyTypes = null;
			try
			{
				assemblyTypes = assembly.GetTypes();
			}
			catch (ReflectionTypeLoadException)
			{
				Log.Error("Exception getting types in assembly " + assembly.ToString());
			}
			if (assemblyTypes == null)
			{
				continue;
			}
			Type[] array = assemblyTypes;
			foreach (Type type in array)
			{
				if (type.IsSubclassOf(baseType))
				{
					yield return type;
				}
			}
		}
	}

	public static IEnumerable<Type> AllLeafSubclasses(this Type baseType)
	{
		return from type in baseType.AllSubclasses()
			where !type.AllSubclasses().Any()
			select type;
	}

	public static IEnumerable<Type> InstantiableDescendantsAndSelf(this Type baseType)
	{
		if (!baseType.IsAbstract)
		{
			yield return baseType;
		}
		foreach (Type descendant in baseType.AllSubclasses())
		{
			if (!descendant.IsAbstract)
			{
				yield return descendant;
			}
		}
	}

	public static Type GetTypeInAnyAssembly(string typeName)
	{
		Type typeInAnyAssemblyRaw = GetTypeInAnyAssemblyRaw(typeName);
		if (typeInAnyAssemblyRaw != null)
		{
			return typeInAnyAssemblyRaw;
		}
		for (int i = 0; i < IgnoredNamespaceNames.Count; i++)
		{
			string typeName2 = IgnoredNamespaceNames[i] + "." + typeName;
			typeInAnyAssemblyRaw = GetTypeInAnyAssemblyRaw(typeName2);
			if (typeInAnyAssemblyRaw != null)
			{
				return typeInAnyAssemblyRaw;
			}
		}
		return null;
	}

	private static Type GetTypeInAnyAssemblyRaw(string typeName)
	{
		foreach (Assembly allActiveAssembly in AllActiveAssemblies)
		{
			Type type = allActiveAssembly.GetType(typeName, throwOnError: false, ignoreCase: true);
			if (type != null)
			{
				return type;
			}
		}
		return null;
	}

	public static string GetTypeNameWithoutIgnoredNamespaces(Type type)
	{
		for (int i = 0; i < IgnoredNamespaceNames.Count; i++)
		{
			if (type.Namespace == IgnoredNamespaceNames[i])
			{
				return type.Name;
			}
		}
		return type.FullName;
	}
}
