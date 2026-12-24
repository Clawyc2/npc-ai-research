using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;

namespace Verse;

public class DefInjectionPackage
{
	private const BindingFlags FieldBindingFlags = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

	public Type defType;

	private Dictionary<string, string> injectionsSimple = new Dictionary<string, string>();

	private Dictionary<string, string> injectionsPath = new Dictionary<string, string>();

	public DefInjectionPackage(Type defType)
	{
		this.defType = defType;
	}

	public void AddDataFromFile(FileInfo file)
	{
		try
		{
			XDocument xDocument = XDocument.Load(file.FullName);
			foreach (XElement item in xDocument.Root.Elements())
			{
				if (item.Name == "rep")
				{
					string value = item.Elements("path").First().Value;
					string value2 = item.Elements("trans").First().Value;
					KeyValuePair<string, string> keyValuePair = new KeyValuePair<string, string>(value, value2);
					injectionsPath.Add(keyValuePair.Key, keyValuePair.Value);
					continue;
				}
				string key = item.Name.ToString();
				string value3 = item.Value;
				value3 = value3.Replace("\\n", "\n");
				KeyValuePair<string, string> keyValuePair2 = new KeyValuePair<string, string>(key, value3);
				if (!keyValuePair2.Key.Contains('.'))
				{
					Log.Error(string.Concat("Error loading DefInjection from file ", file, ": Key lacks a dot: ", keyValuePair2.Key));
				}
				else if (injectionsSimple.ContainsKey(keyValuePair2.Key))
				{
					Log.Error("Duplicate def-linked translation key: " + keyValuePair2.Key);
				}
				else
				{
					injectionsSimple.Add(keyValuePair2.Key, keyValuePair2.Value);
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error(string.Concat("Exception loading translation data from file ", file, ": ", ex));
		}
	}

	public void InjectIntoDefs()
	{
		foreach (KeyValuePair<string, string> item in injectionsPath)
		{
			string[] array = item.Key.Split('.');
			string text = array[0];
			object obj = GenGeneric.InvokeStaticMethodOnGenericType(typeof(DefDatabase<>), defType, "GetNamedSilentFail", text);
			if (obj == null)
			{
				Log.Warning(string.Concat("Def-linked translation error: Found no ", defType, " named ", text, " to match ", item.Key));
			}
			else
			{
				SetDefFieldAtPath(defType, item.Key, item.Value);
			}
		}
		foreach (KeyValuePair<string, string> item2 in injectionsSimple)
		{
			string[] array2 = item2.Key.Split('.');
			string text2 = array2[0];
			object obj2 = GenGeneric.InvokeStaticMethodOnGenericType(typeof(DefDatabase<>), defType, "GetNamedSilentFail", text2);
			if (obj2 == null)
			{
				Log.Warning(string.Concat("Def-linked translation error: Found no ", defType, " named ", text2, " to match ", item2.Key));
			}
			else
			{
				SetDefFieldAtPath(defType, item2.Key, item2.Value);
			}
		}
	}

	private void SetDefFieldAtPath(Type defType, string path, string value)
	{
		try
		{
			List<string> list = path.Split('.').ToList();
			object obj = GenGeneric.InvokeStaticMethodOnGenericType(typeof(DefDatabase<>), defType, "GetNamedSilentFail", list[0]);
			if (obj == null)
			{
				throw new InvalidOperationException("Def named " + list[0] + " not found.");
			}
			list.RemoveAt(0);
			while (list.Count != 1)
			{
				string text = list[0];
				list.RemoveAt(0);
				int num = -1;
				if (text.Contains('['))
				{
					string[] array = text.Split('[');
					string text2 = array[1];
					text2 = text2.Substring(0, text2.Length - 1);
					num = (int)ParseHelper.FromString(text2, typeof(int));
					text = array[0];
				}
				FieldInfo field = obj.GetType().GetField(text, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (num < 0)
				{
					obj = field.GetValue(obj);
					continue;
				}
				object value2 = field.GetValue(obj);
				obj = value2.GetType().GetProperty("Item").GetValue(value2, new object[1] { num });
			}
			obj.GetType().GetField(list[0], BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).SetValue(obj, value);
		}
		catch (Exception ex)
		{
			Log.Error(string.Concat("Exception getting field at path ", path, " in ", defType, ": ", ex.ToString()));
		}
	}
}
