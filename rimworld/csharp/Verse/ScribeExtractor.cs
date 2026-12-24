using System;
using System.Xml;

namespace Verse;

public static class ScribeExtractor
{
	public static T ValueFromNode<T>(XmlNode subNode, T defaultValue)
	{
		if (subNode == null)
		{
			return defaultValue;
		}
		try
		{
			try
			{
				return (T)ParseHelper.FromString(subNode.InnerText, typeof(T));
			}
			catch (Exception ex)
			{
				Log.Error(string.Concat("Parse exception extracting value from node ", subNode.OuterXml, " into a ", typeof(T), ": ", ex.Message));
			}
			return default(T);
		}
		catch (Exception ex2)
		{
			Log.Error("Exception loading XML: " + ex2);
			return defaultValue;
		}
	}

	public static T DefFromNode<T>(XmlNode subNode) where T : Def, new()
	{
		if (subNode == null || subNode.InnerText == null || subNode.InnerText == "null")
		{
			return (T)null;
		}
		T namedSilentFail = DefDatabase<T>.GetNamedSilentFail(subNode.InnerText);
		if (namedSilentFail == null)
		{
			Log.Error(string.Concat("Could not load reference to ", typeof(T), " named ", subNode.InnerText));
		}
		return namedSilentFail;
	}

	public static T DefFromNodeUnsafe<T>(XmlNode subNode)
	{
		return (T)GenGeneric.InvokeStaticGenericMethod(typeof(ScribeExtractor), typeof(T), "DefFromNode", subNode);
	}

	public static T SaveableFromNode<T>(XmlNode subNode, object[] ctorArgs)
	{
		if (subNode == null)
		{
			return default(T);
		}
		XmlAttribute xmlAttribute = subNode.Attributes["IsNull"];
		if (xmlAttribute != null && xmlAttribute.Value == "True")
		{
			return default(T);
		}
		try
		{
			Type type = null;
			XmlAttribute xmlAttribute2 = subNode.Attributes["Class"];
			type = ((xmlAttribute2 == null) ? typeof(T) : GenTypes.GetTypeInAnyAssembly(xmlAttribute2.Value));
			if (type == null)
			{
				throw new ArgumentNullException("classType");
			}
			T val = (T)Activator.CreateInstance(type, ctorArgs);
			LoadCrossRefHandler.RegisterLoadedSaveable((Saveable)(object)val);
			XmlNode curParent = Scribe.curParent;
			Scribe.curParent = subNode;
			((Saveable)(object)val).ExposeData();
			Scribe.curParent = curParent;
			PostLoadInitter.RegisterForPostLoadInit((Saveable)(object)val);
			return val;
		}
		catch (Exception ex)
		{
			T val2 = default(T);
			throw new InvalidOperationException(string.Concat("SaveableFromNode exception: ", ex, "\nSubnode:\n", subNode.OuterXml));
		}
	}

	public static TargetPack TargetPackFromNode(XmlNode subNode, TargetPack defaultValue)
	{
		if (subNode == null)
		{
			LoadIDsWantedBank.RegisterLoadIDReadFromXml(null);
			return defaultValue;
		}
		if (subNode.InnerText[0] == '(')
		{
			LoadIDsWantedBank.RegisterLoadIDReadFromXml(null);
			return IntVec3.FromString(subNode.InnerText);
		}
		LoadIDsWantedBank.RegisterLoadIDReadFromXml(subNode.InnerText);
		return Scribe_TargetPack.PackShouldLoadThingRefValue;
	}
}
