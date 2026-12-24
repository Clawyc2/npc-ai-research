using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Verse;

[XmlRoot("Node")]
public class DiaNodeDef
{
	[DefaultValue("Unnamed")]
	[XmlAttribute]
	public string Name = "Unnamed";

	[XmlAttribute]
	[DefaultValue(false)]
	public bool Unique;

	[XmlElement("Text")]
	public List<string> Texts = new List<string>();

	[XmlElement("Option")]
	public List<DiaOptionDef> OptionList = new List<DiaOptionDef>();

	[XmlIgnore]
	public bool IsRoot = true;

	[XmlIgnore]
	public bool Used;

	[XmlIgnore]
	public DiaNodeType NodeType;

	public void PostLoad()
	{
		int num = 0;
		foreach (string item in Texts.ListFullCopy())
		{
			Texts[num] = item.Replace("\\n", Environment.NewLine);
			num++;
		}
		foreach (DiaOptionDef option in OptionList)
		{
			foreach (DiaNodeDef childNode in option.ChildNodes)
			{
				childNode.PostLoad();
			}
		}
	}
}
