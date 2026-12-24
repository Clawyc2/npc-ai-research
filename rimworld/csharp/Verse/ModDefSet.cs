using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Verse;

public abstract class ModDefSet
{
	public abstract void ReloadAllFromFiles();
}
public class ModDefSet<T> : ModDefSet where T : Def, new()
{
	private Mod mod;

	private List<DefPackage<T>> packages = new List<DefPackage<T>>();

	public IEnumerable<DefPackage<T>> AllPackages
	{
		get
		{
			foreach (DefPackage<T> package in packages)
			{
				yield return package;
			}
		}
	}

	public IEnumerable<T> AllDefs
	{
		get
		{
			foreach (DefPackage<T> pack in packages)
			{
				foreach (T def in pack.defs)
				{
					yield return def;
				}
			}
		}
	}

	public ModDefSet(Mod mod)
	{
		this.mod = mod;
	}

	public override void ReloadAllFromFiles()
	{
		packages.Clear();
		foreach (LoadableXmlAsset item in XmlLoader.XmlAssetsInModFolder(mod, GenFilePaths.DefsPath<T>()))
		{
			DefPackage<T> defPackage = new DefPackage<T>(item.name);
			foreach (T item2 in XmlLoader.AllGameItemsFromAsset<T>(item))
			{
				defPackage.defs.Add(item2);
			}
			packages.Add(defPackage);
		}
	}

	public void AddPackage(DefPackage<T> newPack)
	{
		packages.Add(newPack);
	}

	public T DefNamed(string defName, bool warnOnFailure = true)
	{
		foreach (T allDef in AllDefs)
		{
			if (allDef.defName == defName)
			{
				return allDef;
			}
			if (allDef is SoundDef soundDef && soundDef.eventNames.Contains(defName))
			{
				return allDef;
			}
		}
		if (warnOnFailure)
		{
			Log.Warning(string.Concat("Did not find Def of type ", typeof(T), " named ", defName));
		}
		return (T)null;
	}

	public string UnusedPackageName()
	{
		int num = 1;
		string newPackageName;
		do
		{
			newPackageName = "NewPackage" + num;
			num++;
		}
		while (AllPackages.Where((DefPackage<T> pack) => Path.GetFileNameWithoutExtension(pack.fileName) == newPackageName).Any());
		return newPackageName + ".xml";
	}
}
