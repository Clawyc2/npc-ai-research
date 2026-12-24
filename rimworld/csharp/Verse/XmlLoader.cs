using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UnityEngine;

namespace Verse;

public static class XmlLoader
{
	private static LoadableXmlAsset loadingAsset;

	public static IEnumerable<LoadableXmlAsset> XmlAssetsInModFolder(Mod mod, string folderPath)
	{
		DirectoryInfo di = new DirectoryInfo(Path.Combine(mod.RootFolder, folderPath));
		if (di.Exists)
		{
			FileInfo[] files = di.GetFiles("*.xml", SearchOption.AllDirectories);
			FileInfo[] array = files;
			foreach (FileInfo file in array)
			{
				yield return new LoadableXmlAsset(file.Name, File.ReadAllText(file.FullName));
			}
		}
	}

	public static IEnumerable<T> LoadXmlDataInResourcesFolder<T>(string folderPath) where T : new()
	{
		object[] textObjects = Resources.LoadAll<TextAsset>(folderPath);
		object[] array = textObjects;
		for (int i = 0; i < array.Length; i++)
		{
			TextAsset text = (TextAsset)array[i];
			LoadableXmlAsset asset = new LoadableXmlAsset(text.name, text.text);
			foreach (T item in AllGameItemsFromAsset<T>(asset))
			{
				yield return item;
			}
		}
	}

	public static T ItemFromXmlFile<T>(string filePath) where T : new()
	{
		FileInfo fileInfo = new FileInfo(filePath);
		if (!fileInfo.Exists)
		{
			return new T();
		}
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(File.ReadAllText(fileInfo.FullName));
			T result = XmlToItem.ItemFromXml<T>(xmlDocument.DocumentElement, doPostLoad: false);
			XmlCrossRefLoader.ResolveAllWantedCrossReferences(FailMode.LogErrors);
			return result;
		}
		catch (Exception ex)
		{
			Log.Error("Exception loading file at " + filePath + ". Loading defaults instead. Exception was: " + ex.ToString());
			return new T();
		}
	}

	public static IEnumerable<T> AllGameItemsFromAsset<T>(LoadableXmlAsset asset) where T : new()
	{
		if (loadingAsset != null)
		{
			Log.Error(string.Concat("Tried to load ", asset, " while loading ", loadingAsset, ". This will corrupt the internal state of DataLoader."));
		}
		loadingAsset = asset;
		XmlNodeList assetNodes = null;
		try
		{
			XmlDocument doc = new XmlDocument();
			doc.LoadXml(asset.contents);
			assetNodes = doc.DocumentElement.SelectNodes(typeof(T).Name);
		}
		catch (Exception e)
		{
			Log.Warning("Exception reading " + asset.name + " as XML: " + e.Message + ".");
			loadingAsset = null;
			yield break;
		}
		XmlInheritance.Clear();
		foreach (XmlNode node2 in assetNodes)
		{
			XmlInheritance.TryRegister(node2);
		}
		bool gotData = false;
		foreach (XmlNode node in assetNodes)
		{
			XmlAttribute abstractAtt = node.Attributes["Abstract"];
			if (abstractAtt == null || !(abstractAtt.Value.ToLower() == "true"))
			{
				yield return XmlToItem.ItemFromXml<T>(node, doPostLoad: true);
				gotData = true;
			}
		}
		if (!gotData)
		{
			Log.Error(string.Concat("Found no usable data when trying to get ", typeof(T), "s from file ", asset.name));
		}
		loadingAsset = null;
	}
}
