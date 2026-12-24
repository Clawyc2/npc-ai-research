using System;
using System.Collections.Generic;
using System.Reflection;
using System.Xml;

namespace Verse;

public static class XmlToItem
{
	public static string ListItemName = "li";

	public static string DictionaryKeyName = "key";

	public static string DictionaryValueName = "value";

	private static HashSet<string> loadedFieldNames = new HashSet<string>();

	public static T ItemFromXml<T>(XmlNode xmlRoot, bool doPostLoad) where T : new()
	{
		if (xmlRoot.ChildNodes.Count == 1 && xmlRoot.FirstChild.NodeType == XmlNodeType.CDATA)
		{
			if (typeof(T) != typeof(string))
			{
				Log.Error("CDATA can only be used for strings. Bad xml: " + xmlRoot.OuterXml);
				return default(T);
			}
			return (T)(object)xmlRoot.FirstChild.Value;
		}
		if (xmlRoot.ChildNodes.Count == 1 && xmlRoot.FirstChild.NodeType == XmlNodeType.Text)
		{
			try
			{
				return (T)ParseHelper.FromString(xmlRoot.InnerText, typeof(T));
			}
			catch (Exception ex)
			{
				Log.Error(string.Concat("Exception parsing ", xmlRoot.OuterXml, " to type ", typeof(T), ": ", ex.Message));
			}
			return default(T);
		}
		if (Attribute.IsDefined(typeof(T), typeof(FlagsAttribute)))
		{
			List<T> list = ListFromXml<T>(xmlRoot);
			int num = 0;
			foreach (T item in list)
			{
				int num2 = (int)(object)item;
				num |= num2;
			}
			return (T)(object)num;
		}
		if (typeof(T).HasGenericDefinition(typeof(List<>)))
		{
			MethodInfo method = typeof(XmlToItem).GetMethod("ListFromXml", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			Type[] genericArguments = typeof(T).GetGenericArguments();
			MethodInfo methodInfo = method.MakeGenericMethod(genericArguments);
			object[] parameters = new object[1] { xmlRoot };
			object obj = methodInfo.Invoke(null, parameters);
			return (T)obj;
		}
		if (typeof(T).HasGenericDefinition(typeof(Dictionary<, >)))
		{
			MethodInfo method2 = typeof(XmlToItem).GetMethod("DictionaryFromXml", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			Type[] genericArguments2 = typeof(T).GetGenericArguments();
			MethodInfo methodInfo2 = method2.MakeGenericMethod(genericArguments2);
			object[] parameters2 = new object[1] { xmlRoot };
			object obj2 = methodInfo2.Invoke(null, parameters2);
			return (T)obj2;
		}
		if (!xmlRoot.HasChildNodes)
		{
			if (typeof(T) == typeof(string))
			{
				return (T)(object)string.Empty;
			}
			XmlAttribute xmlAttribute = xmlRoot.Attributes["IsNull"];
			if (xmlAttribute != null && xmlAttribute.Value.ToLowerInvariant() == "true")
			{
				return default(T);
			}
			if (typeof(T).IsGenericType)
			{
				Type genericTypeDefinition = typeof(T).GetGenericTypeDefinition();
				if (genericTypeDefinition == typeof(List<>) || genericTypeDefinition == typeof(HashSet<>) || genericTypeDefinition == typeof(Dictionary<, >))
				{
					return new T();
				}
			}
		}
		xmlRoot = XmlInheritance.NodeCombinedWithParentData(xmlRoot);
		Type type = null;
		XmlAttribute xmlAttribute2 = xmlRoot.Attributes["Class"];
		if (xmlAttribute2 != null)
		{
			type = GenTypes.GetTypeInAnyAssembly(xmlAttribute2.Value);
			if (type == null)
			{
				Log.Error("Could not load class " + xmlAttribute2.Value + " from node " + xmlRoot.OuterXml);
				return default(T);
			}
		}
		else
		{
			type = typeof(T);
		}
		T val = (T)Activator.CreateInstance(type);
		loadedFieldNames.Clear();
		foreach (XmlNode childNode in xmlRoot.ChildNodes)
		{
			if (childNode is XmlComment)
			{
				continue;
			}
			if (loadedFieldNames.Contains(childNode.Name))
			{
				Log.Error(string.Concat("XML ", typeof(T), " defines the same field twice: ", childNode.Name, ". Whole XML:\n\n", xmlRoot.OuterXml));
				continue;
			}
			loadedFieldNames.Add(childNode.Name);
			FieldInfo fieldInfo = val.GetType().GetField(childNode.Name, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (fieldInfo == null)
			{
				FieldInfo[] fields = val.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (FieldInfo fieldInfo2 in fields)
				{
					object[] customAttributes = fieldInfo2.GetCustomAttributes(typeof(LoadAliasAttribute), inherit: true);
					foreach (object obj3 in customAttributes)
					{
						string alias = ((LoadAliasAttribute)obj3).alias;
						if (alias.EqualsIgnoreCase(childNode.Name))
						{
							fieldInfo = fieldInfo2;
							break;
						}
					}
					if (fieldInfo != null)
					{
						break;
					}
				}
			}
			if (fieldInfo == null)
			{
				bool flag = false;
				object[] customAttributes2 = val.GetType().GetCustomAttributes(typeof(IgnoreSavedElementAttribute), inherit: true);
				foreach (object obj4 in customAttributes2)
				{
					string elementToIgnore = ((IgnoreSavedElementAttribute)obj4).elementToIgnore;
					if (string.Equals(elementToIgnore, childNode.Name, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					Log.Warning("XML error: " + childNode.OuterXml + " doesn't correspond to any field in type " + val.GetType().Name + ".");
				}
			}
			else if (typeof(Def).IsAssignableFrom(fieldInfo.FieldType))
			{
				XmlCrossRefLoader.RegisterObjectWantsCrossRef(val, fieldInfo, childNode.InnerText);
			}
			else
			{
				MethodInfo method3 = typeof(XmlToItem).GetMethod("ItemFromXml", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				MethodInfo methodInfo3 = method3.MakeGenericMethod(fieldInfo.FieldType);
				object value = methodInfo3.Invoke(null, new object[2] { childNode, doPostLoad });
				if (!typeof(T).IsValueType)
				{
					fieldInfo.SetValue(val, value);
					continue;
				}
				object obj5 = val;
				fieldInfo.SetValue(obj5, value);
				val = (T)obj5;
			}
		}
		if (doPostLoad)
		{
			val.GetType().GetMethod("PostLoad")?.Invoke(val, null);
		}
		return val;
	}

	private static List<T> ListFromXml<T>(XmlNode listRootNode) where T : new()
	{
		List<T> list = new List<T>();
		try
		{
			bool flag = typeof(Def).IsAssignableFrom(typeof(T));
			foreach (XmlNode childNode in listRootNode.ChildNodes)
			{
				if (CheckListNode(childNode, listRootNode))
				{
					if (flag)
					{
						XmlCrossRefLoader.RegisterListWantsCrossRef(list, childNode.InnerText);
					}
					else
					{
						list.Add(ItemFromXml<T>(childNode, doPostLoad: true));
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error(string.Concat("Exception loading list from XML: ", ex, "\nXML:\n", listRootNode.OuterXml));
		}
		return list;
	}

	private static Dictionary<K, V> DictionaryFromXml<K, V>(XmlNode dictRootNode) where K : new() where V : new()
	{
		Dictionary<K, V> dictionary = new Dictionary<K, V>();
		try
		{
			bool flag = typeof(Def).IsAssignableFrom(typeof(K));
			bool flag2 = typeof(Def).IsAssignableFrom(typeof(V));
			if (!flag && !flag2)
			{
				foreach (XmlNode childNode in dictRootNode.ChildNodes)
				{
					if (CheckListNode(childNode, dictRootNode))
					{
						K key = ItemFromXml<K>(childNode[DictionaryKeyName], doPostLoad: true);
						V value = ItemFromXml<V>(childNode[DictionaryValueName], doPostLoad: true);
						dictionary.Add(key, value);
					}
				}
			}
			else
			{
				foreach (XmlNode childNode2 in dictRootNode.ChildNodes)
				{
					if (CheckListNode(childNode2, dictRootNode))
					{
						XmlCrossRefLoader.RegisterDictionaryWantsCrossRef(dictionary, childNode2);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("Malformed dictionary XML. Node: " + dictRootNode.OuterXml + ".\n\nException: " + ex);
		}
		return dictionary;
	}

	private static bool CheckListNode(XmlNode listEntryNode, XmlNode listRootNode)
	{
		if (listEntryNode is XmlComment)
		{
			return false;
		}
		if (listEntryNode is XmlText)
		{
			Log.Error("XML format error: Raw text found inside a list element. Did you mean to surround it with list item <li> tags? " + listRootNode.OuterXml);
			return false;
		}
		if (listEntryNode.Name != ListItemName)
		{
			Log.Error("XML format error: List item found with name that is not <" + ListItemName + "> in " + listRootNode.OuterXml);
			return false;
		}
		return true;
	}
}
