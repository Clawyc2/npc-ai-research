using System.Collections.Generic;

namespace Verse;

public class DiaNode
{
	public string text;

	public List<DiaOption> options = new List<DiaOption>();

	protected DiaNodeDef def;

	protected Dialog_NodeTree OwnerBox => Find.UIMapRoot.layers.FirstLayerOfType<Dialog_NodeTree>();

	public DiaNode(string text)
	{
		this.text = text;
	}

	public DiaNode(DiaNodeDef newDef)
	{
		def = newDef;
		def.Used = true;
		text = def.Texts.RandomListElement();
		if (def.OptionList.Count > 0)
		{
			foreach (DiaOptionDef option in def.OptionList)
			{
				options.Add(new DiaOption(option));
			}
			return;
		}
		options.Add(new DiaOption("OK".Translate()));
	}

	public void PreClose()
	{
	}
}
