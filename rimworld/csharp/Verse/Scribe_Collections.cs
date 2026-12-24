using System.Collections.Generic;
using System.Xml;

namespace Verse;

public static class Scribe_Collections
{
	public static void LookList<T>(ref List<T> list, string listLabel, LookMode lookMode = LookMode.Undefined, object singleCtorArg = null)
	{
		if (lookMode == LookMode.Undefined)
		{
			if (typeof(T) == typeof(TargetPack))
			{
				lookMode = LookMode.TargetPack;
			}
			else if (typeof(T).IsValueType || typeof(T) == typeof(string))
			{
				lookMode = LookMode.Value;
			}
			else
			{
				if (!typeof(Def).IsAssignableFrom(typeof(T)))
				{
					Log.Error(string.Concat("LookList call with a list of ", typeof(T), " must have lookMode set explicitly."));
					return;
				}
				lookMode = LookMode.DefReference;
			}
		}
		object[] ctorArgs = ((singleCtorArg == null) ? null : new object[1] { singleCtorArg });
		LookList(ref list, listLabel, lookMode, ctorArgs);
	}

	public static void LookList<T>(ref List<T> list, string listLabel, LookMode lookMode, object[] ctorArgs)
	{
		if (Scribe.mode == LoadSaveMode.Saving)
		{
			Scribe.EnterNode(listLabel);
			if (list == null)
			{
				Scribe.WriteAttribute("IsNull", "True");
			}
			else
			{
				foreach (T item5 in list)
				{
					switch (lookMode)
					{
					case LookMode.Value:
					{
						T value3 = item5;
						Scribe_Values.LookValue(ref value3, XmlToItem.ListItemName, default(T), forceSave: true);
						break;
					}
					case LookMode.TargetPack:
					{
						TargetPack value2 = (TargetPack)(object)item5;
						Scribe_TargetPack.LookTargetPack(ref value2, XmlToItem.ListItemName);
						break;
					}
					case LookMode.DefReference:
					{
						Def value = (Def)(object)item5;
						Scribe_Defs.LookDef(ref value, XmlToItem.ListItemName);
						break;
					}
					case LookMode.Deep:
					{
						Saveable target = (Saveable)(object)item5;
						Scribe_Deep.LookDeep(ref target, XmlToItem.ListItemName, ctorArgs);
						break;
					}
					case LookMode.MapReference:
					{
						LoadReferenceable refee = (LoadReferenceable)(object)item5;
						Scribe_References.LookReference(ref refee, XmlToItem.ListItemName);
						break;
					}
					}
				}
			}
			Scribe.ExitNode();
		}
		else if (Scribe.mode == LoadSaveMode.LoadingVars)
		{
			XmlNode xmlNode = Scribe.curParent[listLabel];
			if (xmlNode == null)
			{
				list = null;
				return;
			}
			XmlAttribute xmlAttribute = xmlNode.Attributes["IsNull"];
			if (xmlAttribute != null && xmlAttribute.Value.ToLower() == "true")
			{
				list = null;
				return;
			}
			switch (lookMode)
			{
			case LookMode.Value:
				list = new List<T>();
				{
					foreach (XmlNode childNode in xmlNode.ChildNodes)
					{
						T item = ScribeExtractor.ValueFromNode(childNode, default(T));
						list.Add(item);
					}
					break;
				}
			case LookMode.Deep:
				list = new List<T>();
				{
					foreach (XmlNode childNode2 in xmlNode.ChildNodes)
					{
						T item4 = ScribeExtractor.SaveableFromNode<T>(childNode2, ctorArgs);
						list.Add(item4);
					}
					break;
				}
			case LookMode.DefReference:
				list = new List<T>();
				{
					foreach (XmlNode childNode3 in xmlNode.ChildNodes)
					{
						T item3 = ScribeExtractor.DefFromNodeUnsafe<T>(childNode3);
						list.Add(item3);
					}
					break;
				}
			case LookMode.TargetPack:
				list = new List<T>();
				{
					foreach (XmlNode childNode4 in xmlNode.ChildNodes)
					{
						TargetPack targetPack = ScribeExtractor.TargetPackFromNode(childNode4, TargetPack.Invalid);
						T item2 = (T)(object)targetPack;
						list.Add(item2);
					}
					break;
				}
			case LookMode.MapReference:
			{
				List<string> list2 = new List<string>();
				foreach (XmlNode childNode5 in xmlNode.ChildNodes)
				{
					list2.Add(childNode5.InnerText);
				}
				LoadIDsWantedBank.RegisterLoadIDListReadFromXml(list2);
				break;
			}
			}
		}
		else
		{
			if (Scribe.mode != LoadSaveMode.ResolvingCrossRefs)
			{
				return;
			}
			switch (lookMode)
			{
			case LookMode.MapReference:
				list = LoadCrossRefHandler.NextResolvedRefList<T>();
				break;
			case LookMode.TargetPack:
			{
				if (list == null)
				{
					break;
				}
				for (int i = 0; i < list.Count; i++)
				{
					Thing thing = LoadCrossRefHandler.NextResolvedRef<Thing>();
					IntVec3 loc = ((TargetPack)(object)list[i]).Loc;
					if (thing != null)
					{
						list[i] = (T)(object)new TargetPack(thing);
					}
					else
					{
						list[i] = (T)(object)new TargetPack(loc);
					}
				}
				break;
			}
			}
		}
	}

	public static void LookDictionary<K, V>(ref Dictionary<K, V> dict, string dictLabel, LookMode keyLookMode = LookMode.Undefined, LookMode valueLookMode = LookMode.Undefined) where K : new() where V : new()
	{
		if (Scribe.mode == LoadSaveMode.PostLoadInit)
		{
			return;
		}
		Scribe.EnterNode(dictLabel);
		List<K> list = new List<K>();
		List<V> list2 = new List<V>();
		if (Scribe.mode == LoadSaveMode.Saving)
		{
			foreach (KeyValuePair<K, V> item in dict)
			{
				list.Add(item.Key);
				list2.Add(item.Value);
			}
		}
		LookList(ref list, "keys", keyLookMode);
		LookList(ref list2, "values", valueLookMode);
		if (Scribe.mode == LoadSaveMode.LoadingVars)
		{
			dict.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				dict.Add(list[i], list2[i]);
			}
		}
		Scribe.ExitNode();
	}

	public static void LookHashSet<T>(ref HashSet<T> valueHashSet, string listLabel) where T : Def, new()
	{
		List<T> list = new List<T>();
		if (Scribe.mode == LoadSaveMode.Saving)
		{
			foreach (T item in valueHashSet)
			{
				list.Add(item);
			}
		}
		LookList(ref list, listLabel);
		if (Scribe.mode != LoadSaveMode.LoadingVars)
		{
			return;
		}
		valueHashSet.Clear();
		foreach (T item2 in list)
		{
			valueHashSet.Add(item2);
		}
	}
}
