using System.Reflection;
using UnityEngine;

namespace Verse;

public class Dialog_DebugDrawSettingsMenu : Dialog_OptionLister
{
	public Dialog_DebugDrawSettingsMenu()
	{
		absorbAllInput = true;
		forcePause = true;
	}

	protected override void DoListingItems()
	{
		if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.RightBracket)
		{
			Event.current.Use();
			Close();
		}
		FieldInfo[] fields = typeof(DebugDrawSettings).GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			string str = GenText.SplitCamelCase(fieldInfo.Name);
			str = str.CapitalizeFirst();
			bool checkVal = (bool)fieldInfo.GetValue(null);
			bool flag = checkVal;
			listing.DoLabelCheckbox(str, ref checkVal);
			if (checkVal != flag)
			{
				fieldInfo.SetValue(null, checkVal);
			}
		}
	}
}
