using System.IO;
using System.Xml;

namespace Verse;

public static class Scribe
{
	public static LoadSaveMode mode = LoadSaveMode.Inactive;

	public static XmlNode curParent = null;

	public static bool writingForDebug = false;

	private static Stream saveStream = null;

	private static XmlWriter writer = null;

	private static LoadSaveMode oldMode = mode;

	private static XmlNode oldParent = curParent;

	public static void SaveState()
	{
		oldMode = mode;
		oldParent = curParent;
	}

	public static void RestoreState()
	{
		curParent = oldParent;
		mode = oldMode;
	}

	public static void EnterNode(string elementName)
	{
		if (mode == LoadSaveMode.Saving)
		{
			writer.WriteStartElement(elementName);
		}
		if (mode == LoadSaveMode.LoadingVars)
		{
			curParent = curParent[elementName];
		}
	}

	public static void ExitNode()
	{
		if (mode == LoadSaveMode.Saving)
		{
			writer.WriteEndElement();
		}
		if (mode == LoadSaveMode.LoadingVars)
		{
			curParent = curParent.ParentNode;
		}
	}

	public static void InitLoading(string filePath)
	{
		StreamReader input = new StreamReader(filePath);
		XmlTextReader xmlReader = new XmlTextReader(input);
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(xmlReader);
		curParent = xmlDocument.DocumentElement;
		mode = LoadSaveMode.LoadingVars;
	}

	public static void InitWriting(string filePath)
	{
		mode = LoadSaveMode.Saving;
		saveStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		xmlWriterSettings.IndentChars = "\t";
		writer = XmlWriter.Create(saveStream, xmlWriterSettings);
		writer.WriteStartDocument();
	}

	public static void FinalizeWriting()
	{
		writer.WriteEndDocument();
		writer.Close();
		saveStream.Close();
	}

	public static void WriteElement(string elementName, string value)
	{
		writer.WriteElementString(elementName, value);
	}

	public static void WriteAttribute(string attributeName, string value)
	{
		writer.WriteAttributeString(attributeName, value);
	}

	public static string DebugOutputFor(Saveable saveable)
	{
		using StringWriter stringWriter = new StringWriter();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		xmlWriterSettings.IndentChars = "\t";
		xmlWriterSettings.OmitXmlDeclaration = true;
		using (writer = XmlWriter.Create(stringWriter, xmlWriterSettings))
		{
			LoadSaveMode loadSaveMode = mode;
			mode = LoadSaveMode.Saving;
			writingForDebug = true;
			Scribe_Deep.LookDeep(ref saveable, "Saveable");
			mode = loadSaveMode;
			writingForDebug = false;
			return stringWriter.ToString();
		}
	}
}
