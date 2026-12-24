using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Verse;

public static class MapFiles
{
	public static IEnumerable<FileInfo> AllMapFiles
	{
		get
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(GenFilePaths.SavedMapsFolderPath);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return from f in directoryInfo.GetFiles()
				where f.Extension == ".rwm"
				orderby f.LastWriteTime descending
				select f;
		}
	}

	public static bool IsAutoSave(string mapName)
	{
		if (mapName.Length < 8)
		{
			return false;
		}
		return mapName.Substring(0, 8) == "Autosave";
	}

	public static bool HaveMapNamed(string mapName)
	{
		foreach (string item in AllMapFiles.Select((FileInfo f) => Path.GetFileNameWithoutExtension(f.Name)))
		{
			if (item == mapName)
			{
				return true;
			}
		}
		return false;
	}

	public static string UnusedDefaultName()
	{
		string empty = string.Empty;
		int num = 1;
		do
		{
			empty = "Colony" + num;
			num++;
		}
		while (HaveMapNamed(empty));
		return empty;
	}
}
