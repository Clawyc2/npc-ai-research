using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Verse;

public class Listing_DefTree : Listing_Hierarchy
{
	public Listing_DefTree(Rect rect, float labelColumnWidth)
		: base(rect, labelColumnWidth)
	{
	}

	public void DoContentLines(EditTreeNode node)
	{
		node.DoSpecialPreElements(this);
		if (node.children == null)
		{
			Log.Error(string.Concat(node, " children is null."));
			return;
		}
		foreach (EditTreeNode child in node.children)
		{
			DoNode(child);
		}
	}

	private void DoNode(EditTreeNode node)
	{
		if (node.nodeType == EditTreeNodeType.TerminalValue)
		{
			node.DoSpecialPreElements(this);
			DoOpenCloseWidget(node);
			DrawNodeLabelLeft(node);
			WidgetRow widgetRow = new WidgetRow(labelWidth, curY);
			DoControlButtonsRight(node, widgetRow);
			DoValueEditWidgetRight(node, widgetRow.FinalX);
			EndLine();
			return;
		}
		DoOpenCloseWidget(node);
		DrawNodeLabelLeft(node);
		WidgetRow widgetRow2 = new WidgetRow(labelWidth, curY);
		DoControlButtonsRight(node, widgetRow2);
		DrawExtraInfoText(node, widgetRow2);
		EndLine();
		if (node.isOpen)
		{
			DoContentLines(node);
		}
		if (node.nodeType == EditTreeNodeType.ListRoot)
		{
			node.CheckLatentDelete();
		}
	}

	private void DoControlButtonsRight(EditTreeNode node, WidgetRow widgetRow)
	{
		if (node.HasNewButton && widgetRow.DoIconButton(ButtonTex.NewItem))
		{
			Action<object> addAction = delegate(object o)
			{
				node.owningField.SetValue(node.owningObj, o);
				node.parentNode.RebuildChildNodes();
			};
			MakeCreateNewObjectMenu(node, node.owningField, node.owningField.FieldType, addAction);
		}
		if (node.nodeType == EditTreeNodeType.ListRoot && widgetRow.DoIconButton(ButtonTex.Add))
		{
			Type baseType = node.obj.GetType().GetGenericArguments()[0];
			Action<object> addAction2 = delegate(object o)
			{
				node.obj.GetType().GetMethod("Add").Invoke(node.obj, new object[1] { o });
			};
			MakeCreateNewObjectMenu(node, node.owningField, baseType, addAction2);
		}
		if (node.HasDeleteButton && widgetRow.DoIconButton(ButtonTex.DeleteX))
		{
			node.Delete();
		}
	}

	private void DrawExtraInfoText(EditTreeNode node, WidgetRow widgetRow)
	{
		string extraInfoText = node.ExtraInfoText;
		if (extraInfoText != string.Empty)
		{
			if (extraInfoText == "null")
			{
				GUI.color = new Color(1f, 0.6f, 0.6f, 0.5f);
			}
			else
			{
				GUI.color = new Color(1f, 1f, 1f, 0.5f);
			}
			widgetRow.DoLabel(extraInfoText);
			GUI.color = Color.white;
		}
	}

	protected void DrawNodeLabelLeft(EditTreeNode node)
	{
		string tipText = string.Empty;
		if (node.owningField != null)
		{
			DescriptionAttribute[] array = (DescriptionAttribute[])node.owningField.GetCustomAttributes(typeof(DescriptionAttribute), inherit: true);
			if (array.Length > 0)
			{
				tipText = array[0].description;
			}
		}
		DrawLabelLeft(node.LabelText, tipText, node.nestLevel);
	}

	protected void MakeCreateNewObjectMenu(EditTreeNode owningNode, FieldInfo owningField, Type baseType, Action<object> addAction)
	{
		List<Type> list = baseType.InstantiableDescendantsAndSelf().ToList();
		List<FloatMenuOption> list2 = new List<FloatMenuOption>();
		foreach (Type item in list)
		{
			Type creatingType = item;
			Action action = delegate
			{
				owningNode.isOpen = true;
				object obj = ((creatingType != typeof(string)) ? Activator.CreateInstance(creatingType) : string.Empty);
				addAction(obj);
				if (owningNode != null)
				{
					owningNode.RebuildChildNodes();
				}
			};
			list2.Add(new FloatMenuOption(item.ToString(), action));
		}
		Find.LayerStack.Add(new Layer_FloatMenu(list2));
	}

	protected void DoValueEditWidgetRight(EditTreeNode node, float leftX)
	{
		if (node.nodeType != EditTreeNodeType.TerminalValue)
		{
			throw new ArgumentException();
		}
		Rect rect = new Rect(leftX, curY, base.WholeColumnWidth - leftX, 21f);
		object obj = node.Value;
		Type objectType = node.ObjectType;
		if (objectType == typeof(string))
		{
			string text = (string)obj;
			string text2 = text;
			if (text2 == null)
			{
				text2 = string.Empty;
			}
			string text3 = text2;
			text2 = Widgets.TextField(rect, text2);
			if (text2 != text3)
			{
				text = text2;
			}
			obj = text;
		}
		else if (objectType == typeof(bool))
		{
			bool checkboxValue = (bool)obj;
			Widgets.Checkbox(new Vector2(rect.x, rect.y), ref checkboxValue, 21f);
			obj = checkboxValue;
		}
		else if (objectType == typeof(int))
		{
			rect.width = 100f;
			string s = Widgets.TextField(rect, obj.ToString());
			if (int.TryParse(s, out var result))
			{
				obj = result;
			}
		}
		else if (objectType == typeof(float))
		{
			EditSliderRangeAttribute[] array = (EditSliderRangeAttribute[])node.owningField.GetCustomAttributes(typeof(EditSliderRangeAttribute), inherit: true);
			if (array.Length > 0)
			{
				float value = (float)obj;
				Rect position = new Rect(labelWidth + 60f + 4f, curY, editAreaWidth - 60f - 8f, 21f);
				value = GUI.HorizontalSlider(position, value, array[0].min, array[0].max);
				obj = value;
			}
			rect.width = 60f;
			string text4 = obj.ToString();
			text4 = Widgets.TextField(rect, text4);
			if (float.TryParse(text4, out var result2))
			{
				obj = result2;
			}
		}
		else if (objectType.IsEnum)
		{
			if (Widgets.TextButton(rect, obj.ToString()))
			{
				List<FloatMenuOption> list = new List<FloatMenuOption>();
				foreach (object value2 in Enum.GetValues(objectType))
				{
					object localVal = value2;
					list.Add(new FloatMenuOption(value2.ToString(), delegate
					{
						node.Value = localVal;
					}));
				}
				Find.LayerStack.Add(new Layer_FloatMenu(list));
			}
		}
		else if (objectType == typeof(FloatRange))
		{
			Rect rect2 = new Rect(rect);
			rect2.width = rect.width / 4f;
			Rect rect3 = new Rect(rect);
			rect3.width = rect.width / 2f;
			rect3.x = rect.x + rect.width / 4f;
			rect3.height = rect.height / 2f;
			rect3.width -= 21f;
			Rect butRect = new Rect(rect3);
			butRect.x = rect3.xMax;
			butRect.height = 21f;
			butRect.width = 21f;
			Rect rect4 = new Rect(rect);
			rect4.x = rect.x + rect.width * 0.75f;
			rect4.width = rect.width / 4f;
			float leftValue = 0f;
			float rightValue = 100f;
			EditSliderRangeAttribute[] array2 = (EditSliderRangeAttribute[])node.owningField.GetCustomAttributes(typeof(EditSliderRangeAttribute), inherit: true);
			if (array2.Length > 0)
			{
				leftValue = array2[0].min;
				rightValue = array2[0].max;
			}
			FloatRange floatRange = (FloatRange)obj;
			floatRange.max = GUI.HorizontalSlider(rect3, floatRange.max, leftValue, rightValue);
			rect3.y += rect.height / 2f;
			floatRange.min = GUI.HorizontalSlider(rect3, floatRange.min, leftValue, rightValue);
			if (Widgets.ImageButton(butRect, ButtonTex.RangeMatch))
			{
				floatRange.max = floatRange.min;
			}
			float.TryParse(Widgets.TextField(rect2, floatRange.min.ToString()), out floatRange.min);
			float.TryParse(Widgets.TextField(rect4, floatRange.max.ToString()), out floatRange.max);
			obj = floatRange;
		}
		else
		{
			GUI.color = new Color(1f, 1f, 1f, 0.4f);
			Widgets.Label(rect, "uneditable value type");
			GUI.color = Color.white;
		}
		node.Value = obj;
	}
}
