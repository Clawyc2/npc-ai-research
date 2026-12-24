using System.Collections.Generic;

namespace Verse;

public class ConceptDef : Def
{
	public int priority = 9999;

	public bool noteTeaches;

	public bool needsOpportunity;

	public bool opportunityDecays = true;

	public List<string> helpTextKeys = new List<string>();

	public string highlightTag;

	public override void PostLoad()
	{
		base.PostLoad();
		if (defName == "UnnamedDef")
		{
			defName = defName.ToString();
		}
	}

	public override IEnumerable<string> ConfigErrors()
	{
		foreach (string item in base.ConfigErrors())
		{
			yield return item;
		}
		if (priority > 1000)
		{
			yield return "Priority isn't set properly.";
		}
		if (helpTextKeys.Count == 0 || helpTextKeys[0].Length == 0)
		{
			yield return "No help texts.";
		}
	}

	public static ConceptDef Named(string defName)
	{
		return DefDatabase<ConceptDef>.GetNamed(defName);
	}
}
