using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;

namespace Verse;

public class DefPackage<T> where T : Def, new()
{
	public string fileName = "NamelessPackage";

	public List<T> defs = new List<T>();

	public DefPackage(string name)
	{
		fileName = name;
	}

	public IEnumerator<T> GetEnumerator()
	{
		foreach (T def in defs)
		{
			yield return def;
		}
	}

	public void AddDef(T def)
	{
		defs.Add(def);
	}

	public void RemoveDef(T def)
	{
		if (def == null)
		{
			throw new ArgumentNullException("def");
		}
		if (!defs.Contains(def))
		{
			throw new InvalidOperationException(string.Concat("Package ", this, " cannot remove ", def, " because it doesn't contain it."));
		}
		defs.Remove(def);
	}

	public void SaveIn(Mod mod)
	{
		string path = Path.Combine(mod.RootFolder, GenFilePaths.DefsPath<T>());
		string text = Path.Combine(path, fileName);
		XDocument xDocument = new XDocument();
		XElement xElement = new XElement("DefPackage-" + typeof(T).Name);
		xDocument.Add(xElement);
		try
		{
			foreach (T def in defs)
			{
				XElement content = XmlSaver.XElementFromObject(def, typeof(T));
				xElement.Add(content);
			}
			XmlSaveFormatter.AddWhitespaceFromRoot(xElement);
			SaveOptions options = SaveOptions.DisableFormatting;
			xDocument.Save(text, options);
			Messages.Message("Saved in " + text, MessageSound.Benefit);
		}
		catch (Exception ex)
		{
			Messages.Message("Exception saving XML: " + ex.ToString(), MessageSound.Negative);
			throw;
		}
	}

	public override string ToString()
	{
		return fileName;
	}
}
