using System.Collections.Generic;
using System.Xml.Serialization;

namespace Verse;

public class DiaOptionDef
{
	public string Text = "OK".Translate();

	[XmlElement("Node")]
	public List<DiaNodeDef> ChildNodes = new List<DiaNodeDef>();

	[XmlElement("NodeName")]
	[DefaultValue("")]
	public List<string> ChildNodeNames = new List<string>();

	public DiaNodeDef RandomLinkNode()
	{
		List<DiaNodeDef> list = ChildNodes.ListFullCopy();
		foreach (string childNodeName in ChildNodeNames)
		{
			list.Add(DialogDatabase.GetNodeNamed(childNodeName));
		}
		foreach (DiaNodeDef item in list)
		{
			if (item.Unique && item.Used)
			{
				list.Remove(item);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		return list.RandomListElement();
	}
}
