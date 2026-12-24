using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace Verse;

public class Mod
{
	public string name;

	private ModContentHolder<AudioClip> audioClips;

	private ModContentHolder<Texture2D> textures;

	private ModContentHolder<string> strings;

	public ModAssemblyHandler assemblies;

	private Dictionary<Type, ModDefSet> defSets = new Dictionary<Type, ModDefSet>();

	public static readonly string CoreModFolderName = "Core";

	public string RootFolder => Path.Combine(GenFilePaths.ModsFolderPath, name);

	public IEnumerable<ModDefSet> AllDefSets
	{
		get
		{
			foreach (Type defType in typeof(Def).AllSubclasses())
			{
				MethodInfo method = typeof(Mod).GetMethod("DefSetOf", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				MethodInfo genericMethod = method.MakeGenericMethod(defType);
				yield return (ModDefSet)genericMethod.Invoke(this, null);
			}
		}
	}

	public int OverwritePriority
	{
		get
		{
			if (name == CoreModFolderName)
			{
				return 0;
			}
			return 1;
		}
	}

	public Mod(string name)
	{
		this.name = name;
		audioClips = new ModContentHolder<AudioClip>(this);
		textures = new ModContentHolder<Texture2D>(this);
		strings = new ModContentHolder<string>(this);
		assemblies = new ModAssemblyHandler(this);
	}

	public ModDefSet<T> DefSetOf<T>() where T : Def, new()
	{
		ModDefSet value = null;
		if (!defSets.TryGetValue(typeof(T), out value))
		{
			value = new ModDefSet<T>(this);
			defSets.Add(typeof(T), value);
		}
		return (ModDefSet<T>)value;
	}

	public void ClearDestroy()
	{
		audioClips.ClearDestroy();
		textures.ClearDestroy();
	}

	public ModContentHolder<T> GetContentHolder<T>() where T : class
	{
		if (typeof(T) == typeof(Texture2D))
		{
			return (ModContentHolder<T>)(object)textures;
		}
		if (typeof(T) == typeof(AudioClip))
		{
			return (ModContentHolder<T>)(object)audioClips;
		}
		if (typeof(T) == typeof(string))
		{
			return (ModContentHolder<T>)(object)strings;
		}
		Log.Error("Mod lacks manager for asset type " + strings);
		return null;
	}

	public void ReloadAllContent()
	{
		audioClips.ReloadAll();
		textures.ReloadAll();
		strings.ReloadAll();
		assemblies.ReloadAll();
		DeepProfiler.Start("Loading defs from all def sets");
		foreach (ModDefSet allDefSet in AllDefSets)
		{
			allDefSet.ReloadAllFromFiles();
		}
		DeepProfiler.End();
	}

	public override string ToString()
	{
		return name;
	}
}
