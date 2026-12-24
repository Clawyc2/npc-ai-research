using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Verse;

public static class GenFile
{
	public static string TextFromRawFile(string filePath)
	{
		return File.ReadAllText(filePath);
	}

	public static string TextFromResourceFile(string filePath)
	{
		TextAsset textAsset = Resources.Load("Text/" + filePath) as TextAsset;
		if (textAsset == null)
		{
			Log.Message("Found no text asset in resources at " + filePath);
			return null;
		}
		return GetTextWithoutBOM(textAsset);
	}

	public static string GetTextWithoutBOM(TextAsset textAsset)
	{
		MemoryStream memoryStream = new MemoryStream(textAsset.bytes);
		StreamReader streamReader = new StreamReader(memoryStream, detectEncodingFromByteOrderMarks: true);
		string result = streamReader.ReadToEnd();
		streamReader.Close();
		memoryStream.Close();
		return result;
	}

	public static IEnumerable<string> LinesFromFile(string filePath)
	{
		string rawText = TextFromResourceFile(filePath);
		foreach (string item in GenText.LinesFromString(rawText))
		{
			yield return item;
		}
	}

	public static void DirectoryCopy(string sourceDirName, string destDirName, bool copySubDirs)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(sourceDirName);
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		if (!directoryInfo.Exists)
		{
			throw new DirectoryNotFoundException("Source directory does not exist or could not be found: " + sourceDirName);
		}
		if (!Directory.Exists(destDirName))
		{
			Directory.CreateDirectory(destDirName);
		}
		FileInfo[] files = directoryInfo.GetFiles();
		FileInfo[] array = files;
		foreach (FileInfo fileInfo in array)
		{
			string destFileName = Path.Combine(destDirName, fileInfo.Name);
			fileInfo.CopyTo(destFileName, overwrite: false);
		}
		if (copySubDirs)
		{
			DirectoryInfo[] array2 = directories;
			foreach (DirectoryInfo directoryInfo2 in array2)
			{
				string destDirName2 = Path.Combine(destDirName, directoryInfo2.Name);
				DirectoryCopy(directoryInfo2.FullName, destDirName2, copySubDirs);
			}
		}
	}
}
