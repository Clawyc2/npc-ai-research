using System.Collections.Generic;
using System.Reflection;
using System.Xml;

namespace Verse;

public static class XmlCrossRefLoader
{
	private abstract class WantedRef
	{
		public object wanter;

		public abstract bool TryResolve(FailMode failReportMode);
	}

	private class WantedRefForObject : WantedRef
	{
		public FieldInfo fi;

		public string defName;

		public WantedRefForObject(object wanter, FieldInfo fi, string targetDefName)
		{
			base.wanter = wanter;
			this.fi = fi;
			defName = targetDefName;
		}

		public override bool TryResolve(FailMode failReportMode)
		{
			if (fi == null)
			{
				Log.Error("Trying to resolve null field for def named " + defName);
				return false;
			}
			Def def = XmlLoadHelper.GetDef(fi.FieldType, defName);
			if (def == null)
			{
				if (failReportMode == FailMode.LogErrors)
				{
					Log.Error(string.Concat("Could not resolve cross-reference: No ", fi.FieldType, " named ", defName, " found to give to ", wanter.GetType().ToString(), " ", wanter.ToString()));
				}
				return false;
			}
			fi.SetValue(wanter, def);
			return true;
		}
	}

	private class WantedRefForList<T> : WantedRef where T : new()
	{
		private List<string> defNames = new List<string>();

		public WantedRefForList(object wanter)
		{
			base.wanter = wanter;
		}

		public void AddWantedListEntry(string newTargetDefName)
		{
			defNames.Add(newTargetDefName);
		}

		public override bool TryResolve(FailMode failReportMode)
		{
			bool flag = false;
			for (int i = 0; i < defNames.Count; i++)
			{
				T val = XmlLoadHelper.TryResolveDef<T>(defNames[i], failReportMode);
				if (val != null)
				{
					((List<T>)wanter).Add(val);
					defNames.RemoveAt(i);
					i--;
				}
				else
				{
					flag = true;
				}
			}
			return !flag;
		}
	}

	private class WantedRefForDictionary<K, V> : WantedRef where K : new() where V : new()
	{
		private List<XmlNode> wantedDictRefs = new List<XmlNode>();

		public WantedRefForDictionary(object wanter)
		{
			base.wanter = wanter;
		}

		public void AddWantedDictEntry(XmlNode entryNode)
		{
			wantedDictRefs.Add(entryNode);
		}

		public override bool TryResolve(FailMode failReportMode)
		{
			failReportMode = FailMode.LogErrors;
			bool flag = typeof(Def).IsAssignableFrom(typeof(K));
			bool flag2 = typeof(Def).IsAssignableFrom(typeof(V));
			List<Pair<K, V>> list = new List<Pair<K, V>>();
			foreach (XmlNode wantedDictRef in wantedDictRefs)
			{
				XmlNode xmlNode = wantedDictRef[XmlToItem.DictionaryKeyName];
				XmlNode xmlNode2 = wantedDictRef[XmlToItem.DictionaryValueName];
				Pair<K, V> pair = new Pair<K, V>();
				if (flag)
				{
					pair.First = XmlLoadHelper.TryResolveDef<K>(xmlNode.InnerText, failReportMode);
				}
				else
				{
					pair.First = XmlToItem.ItemFromXml<K>(xmlNode, doPostLoad: true);
				}
				if (flag2)
				{
					pair.Second = XmlLoadHelper.TryResolveDef<V>(xmlNode2.InnerText, failReportMode);
				}
				else
				{
					pair.Second = XmlToItem.ItemFromXml<V>(xmlNode2, doPostLoad: true);
				}
				list.Add(pair);
			}
			Dictionary<K, V> dictionary = (Dictionary<K, V>)wanter;
			dictionary.Clear();
			foreach (Pair<K, V> item in list)
			{
				dictionary.Add(item.First, item.Second);
			}
			return true;
		}
	}

	private static List<WantedRef> wantedRefs = new List<WantedRef>();

	public static void RegisterObjectWantsCrossRef(object wanter, FieldInfo fi, string targetDefName)
	{
		WantedRefForObject item = new WantedRefForObject(wanter, fi, targetDefName);
		wantedRefs.Add(item);
	}

	public static void RegisterObjectWantsCrossRef(object wanter, string fieldName, string targetDefName)
	{
		WantedRefForObject item = new WantedRefForObject(wanter, wanter.GetType().GetField(fieldName), targetDefName);
		wantedRefs.Add(item);
	}

	public static void RegisterListWantsCrossRef<T>(List<T> wanterList, string targetDefName) where T : new()
	{
		WantedRefForList<T> wantedRefForList = null;
		foreach (WantedRef wantedRef in wantedRefs)
		{
			if (wantedRef.wanter == wanterList)
			{
				wantedRefForList = (WantedRefForList<T>)wantedRef;
				break;
			}
		}
		if (wantedRefForList == null)
		{
			wantedRefForList = new WantedRefForList<T>(wanterList);
			wantedRefs.Add(wantedRefForList);
		}
		wantedRefForList.AddWantedListEntry(targetDefName);
	}

	public static void RegisterDictionaryWantsCrossRef<K, V>(Dictionary<K, V> wanterDict, XmlNode entryNode) where K : new() where V : new()
	{
		WantedRefForDictionary<K, V> wantedRefForDictionary = null;
		foreach (WantedRef wantedRef in wantedRefs)
		{
			if (wantedRef.wanter == wanterDict)
			{
				wantedRefForDictionary = (WantedRefForDictionary<K, V>)wantedRef;
				break;
			}
		}
		if (wantedRefForDictionary == null)
		{
			wantedRefForDictionary = new WantedRefForDictionary<K, V>(wanterDict);
			wantedRefs.Add(wantedRefForDictionary);
		}
		wantedRefForDictionary.AddWantedDictEntry(entryNode);
	}

	public static void ResolveAllWantedCrossReferences(FailMode failReportMode)
	{
		foreach (WantedRef item in wantedRefs.ListFullCopy())
		{
			if (item.TryResolve(failReportMode))
			{
				wantedRefs.Remove(item);
			}
		}
	}
}
