using System.IO;
using UnityEngine;

namespace Verse;

public class InstalledMod
{
	public DirectoryInfo dir;

	public Texture2D previewImage;

	public ModMetaData meta = new ModMetaData();

	public string Name
	{
		get
		{
			return meta.name;
		}
		set
		{
			meta.name = value;
		}
	}

	public string Author => meta.author;

	public string Url => meta.url;

	public string TargetVersion => meta.targetVersion;

	public string Description => meta.description;

	public string FolderName => dir.Name;

	public bool Active
	{
		get
		{
			return ModsConfig.IsActive(FolderName);
		}
		set
		{
			ModsConfig.SetActive(FolderName, value);
		}
	}

	public InstalledMod(DirectoryInfo dir)
	{
		this.dir = dir;
		meta = XmlLoader.ItemFromXmlFile<ModMetaData>(dir.FullName + "/About/About.xml");
		if (meta.name == string.Empty)
		{
			meta.name = FolderName;
		}
		string rawPath = "file:///" + dir.FullName + "/About/Preview.png";
		rawPath = GenFilePaths.SafeFilePath(rawPath);
		WWW wWW = new WWW(rawPath);
		int num = 0;
		while (!wWW.isDone)
		{
			num++;
		}
		if (wWW.error == null)
		{
			previewImage = wWW.texture;
		}
	}
}
