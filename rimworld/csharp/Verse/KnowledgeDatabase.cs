using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;

namespace Verse;

public static class KnowledgeDatabase
{
	private class KnowledgeData
	{
		public Dictionary<ConceptDef, float> knowledge = new Dictionary<ConceptDef, float>();

		public KnowledgeData()
		{
			foreach (ConceptDef allDef in DefDatabase<ConceptDef>.AllDefs)
			{
				knowledge.Add(allDef, 0f);
			}
		}
	}

	private static KnowledgeData data;

	static KnowledgeDatabase()
	{
		ReloadAndRebind();
	}

	public static void ReloadAndRebind()
	{
		data = XmlLoader.ItemFromXmlFile<KnowledgeData>(GenFilePaths.KnowledgeFilePath);
		foreach (ConceptDef allDef in DefDatabase<ConceptDef>.AllDefs)
		{
			if (!data.knowledge.ContainsKey(allDef))
			{
				Log.Warning(string.Concat("Knowledge data was missing key ", allDef, ". Adding it..."));
				data.knowledge.Add(allDef, 0f);
			}
		}
	}

	public static void ResetPersistent()
	{
		FileInfo fileInfo = new FileInfo(GenFilePaths.KnowledgeFilePath);
		if (fileInfo.Exists)
		{
			fileInfo.Delete();
		}
		data = new KnowledgeData();
	}

	public static void Save()
	{
		try
		{
			XDocument xDocument = new XDocument();
			XElement content = XmlSaver.XElementFromObject(data, typeof(KnowledgeData));
			xDocument.Add(content);
			xDocument.Save(GenFilePaths.KnowledgeFilePath);
		}
		catch (Exception ex)
		{
			Log.Error("Exception saving knowledge database: " + ex);
		}
	}

	public static float GetKnowledge(ConceptDef conc)
	{
		if (conc == null)
		{
			Log.Error("Cannot get knowledge for null ConceptDef.");
			return 100f;
		}
		return data.knowledge[conc];
	}

	public static void SetKnowledge(ConceptDef conc, float know)
	{
		data.knowledge[conc] = know;
	}

	public static bool IsLockedComplete(ConceptDef conc)
	{
		return data.knowledge[conc] > 99.9f;
	}

	public static void KnowledgeDemonstrated(ConceptDef conc, KnowledgeAmount know)
	{
		float num = 1000f;
		switch (know)
		{
		case KnowledgeAmount.GuiFrame:
			num = 0.08f;
			break;
		case KnowledgeAmount.FrameInteraction:
			num = 0.75f;
			break;
		case KnowledgeAmount.TinyInteraction:
			num = 3f;
			break;
		case KnowledgeAmount.SmallInteraction:
			num = 10f;
			break;
		case KnowledgeAmount.SpecificInteraction:
			num = 40f;
			break;
		case KnowledgeAmount.Total:
			num = 100f;
			break;
		case KnowledgeAmount.NoteClosed:
			num = 50f;
			break;
		case KnowledgeAmount.NoteTaught:
			num = 100f;
			break;
		default:
			Log.Error("Missing knowledge amount for " + know);
			break;
		}
		float knowledge = GetKnowledge(conc);
		knowledge += num;
		if (knowledge > 100f)
		{
			knowledge = 100f;
		}
		SetKnowledge(conc, knowledge);
		Find.ConceptTracker.Notify_KnowledgeDemonstrated(conc);
	}
}
