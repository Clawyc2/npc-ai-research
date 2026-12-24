using System.Collections.Generic;
using System.Xml;

namespace Verse;

public static class XmlInheritance
{
	private static Dictionary<string, XmlNode> nodesByName = new Dictionary<string, XmlNode>();

	private static HashSet<string> usedNodeNames = new HashSet<string>();

	public static void TryRegister(XmlNode node)
	{
		XmlAttribute xmlAttribute = node.Attributes["Name"];
		if (xmlAttribute != null)
		{
			if (nodesByName.ContainsKey(xmlAttribute.Value))
			{
				Log.Warning("Duplicate inheritance name " + xmlAttribute.Value);
			}
			else
			{
				nodesByName.Add(xmlAttribute.Value, node);
			}
		}
	}

	private static void CheckForDuplicateNodes(XmlNode originalNode)
	{
		foreach (XmlNode childNode in originalNode.ChildNodes)
		{
			if (!(childNode.Name == XmlToItem.ListItemName))
			{
				if (usedNodeNames.Contains(childNode.Name))
				{
					Log.Error("Duplicate XML node name " + childNode.Name + " in this XML block: " + originalNode.OuterXml);
				}
				else
				{
					usedNodeNames.Add(childNode.Name);
				}
			}
		}
		usedNodeNames.Clear();
	}

	public static XmlNode NodeCombinedWithParentData(XmlNode originalNode)
	{
		XmlAttribute xmlAttribute = originalNode.Attributes["ParentName"];
		if (xmlAttribute == null)
		{
			return originalNode;
		}
		CheckForDuplicateNodes(originalNode);
		if (!TryGetRegisteredNodeNamed(xmlAttribute.Value, out var node))
		{
			Log.Error("Failed to find inheritance parent named " + xmlAttribute.Value + " for " + originalNode.Name + ". Full text follows.\n\n" + originalNode.OuterXml);
			return originalNode;
		}
		XmlNode originalNode2 = node.CloneNode(deep: true);
		originalNode2 = NodeCombinedWithParentData(originalNode2);
		originalNode2.Attributes.RemoveAll();
		foreach (XmlAttribute attribute in originalNode.Attributes)
		{
			XmlAttribute node2 = (XmlAttribute)attribute.CloneNode(deep: true);
			originalNode2.Attributes.Append(node2);
		}
		RecursiveNodeCopyOverwriteElements(originalNode, originalNode2);
		return originalNode2;
	}

	private static void RecursiveNodeCopyOverwriteElements(XmlNode source, XmlNode target)
	{
		if (source.ChildNodes.Count == 0)
		{
			while (target.HasChildNodes)
			{
				target.RemoveChild(target.FirstChild);
			}
		}
		if (source.ChildNodes.Count == 1 && source.FirstChild.NodeType == XmlNodeType.Text)
		{
			while (target.HasChildNodes)
			{
				target.RemoveChild(target.FirstChild);
			}
			target.AppendChild(source.FirstChild.CloneNode(deep: true));
			return;
		}
		foreach (XmlNode item in source)
		{
			if (item.Name == XmlToItem.ListItemName)
			{
				target.AppendChild(item.CloneNode(deep: true));
				continue;
			}
			XmlNode xmlNode2 = target[item.Name];
			if (xmlNode2 != null)
			{
				RecursiveNodeCopyOverwriteElements(item, xmlNode2);
			}
			else
			{
				target.AppendChild(item.CloneNode(deep: true));
			}
		}
	}

	public static bool TryGetRegisteredNodeNamed(string nodeName, out XmlNode node)
	{
		return nodesByName.TryGetValue(nodeName, out node);
	}

	public static void Clear()
	{
		nodesByName.Clear();
	}
}
