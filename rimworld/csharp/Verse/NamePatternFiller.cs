using System.Collections.Generic;

namespace Verse;

public class NamePatternFiller
{
	public string keyString;

	public List<string> fillIns = new List<string>();

	public List<string> fillInFiles = new List<string>();

	public void PostLoad()
	{
		foreach (string fillInFile in fillInFiles)
		{
			string text = ContentFinder<string>.Get(fillInFile);
			if (text == null)
			{
				continue;
			}
			foreach (string item in GenText.LinesFromString(text))
			{
				fillIns.Add(item);
			}
		}
	}
}
