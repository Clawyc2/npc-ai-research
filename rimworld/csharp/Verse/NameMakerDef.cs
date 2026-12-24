using System.Collections.Generic;
using System.Text;

namespace Verse;

public class NameMakerDef : Def
{
	public List<string> patterns = new List<string>();

	public List<NamePatternFiller> patternFillers = new List<NamePatternFiller>();

	public bool testOnLoad;

	public string GetRandomName(IEnumerable<string> extantNames = null)
	{
		int num = 0;
		string text = "Name";
		bool flag;
		do
		{
			text = patterns.RandomListElement();
			foreach (NamePatternFiller patternFiller in patternFillers)
			{
				while (text.Contains(patternFiller.keyString))
				{
					text = text.ReplaceFirst(patternFiller.keyString, patternFiller.fillIns.RandomListElement());
				}
			}
			num++;
			if (num > 50)
			{
				break;
			}
			flag = false;
			if (extantNames == null)
			{
				continue;
			}
			foreach (string extantName in extantNames)
			{
				if (GenText.NamesOverlap(extantName, text))
				{
					flag = true;
					break;
				}
			}
		}
		while (flag);
		return GenText.ToTitleCaseSmart(text);
	}

	public override void PostLoad()
	{
		base.PostLoad();
		foreach (NamePatternFiller patternFiller in patternFillers)
		{
			patternFiller.PostLoad();
		}
	}

	public override void ResolveReferences()
	{
		base.ResolveReferences();
		if (testOnLoad)
		{
			OutputTestNames();
		}
	}

	private void OutputTestNames()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Test names for " + defName + ":");
		for (int i = 0; i < 100; i++)
		{
			stringBuilder.AppendLine(GetRandomName());
		}
		Log.Message(stringBuilder.ToString());
	}

	public static NameMakerDef Named(string defName)
	{
		return DefDatabase<NameMakerDef>.GetNamed(defName);
	}
}
