using UnityEngine;
using Verse;

namespace RimWorld;

public class GlobalControls
{
	public const float Width = 134f;

	private DialogButtons dialogButtons = new DialogButtons();

	private WidgetRow rowVisibility = new WidgetRow();

	public void GlobalControlsOnGUI()
	{
		float num = (float)Screen.width - 134f;
		float num2 = Screen.height;
		Rect rect = new Rect(num, num2 - 170f, 134f, 170f);
		dialogButtons.DialogButtonsOnGUI(rect);
		num2 -= rect.height;
		num2 -= 4f;
		Vector2 timeButSize = TimeControls.TimeButSize;
		float y = timeButSize.y;
		rowVisibility.Init(num, num2 - y);
		Find.PlaySettings.DoVisibilityControls(rowVisibility);
		num2 -= y;
		num2 -= 4f;
		Vector2 timeButSize2 = TimeControls.TimeButSize;
		float y2 = timeButSize2.y;
		Rect timerRect = new Rect(num, num2 - y2, 134f, y2);
		TimeControls.DoTimeControlsGUI(timerRect);
		num2 -= timerRect.height;
		num2 -= 4f;
		Rect dateRect = new Rect(num, num2 - 44f, 134f, 44f);
		DateReadout.DateOnGUI(dateRect);
		num2 -= dateRect.height;
		Rect rect2 = new Rect(num - 30f, num2 - 26f, 164f, 26f);
		Find.WeatherManager.DoWeatherGUI(rect2);
		num2 -= rect2.height;
		float num3 = 164f;
		float num4 = Find.MapConditionManager.TotalHeightAt(num3 - 15f);
		Rect rect3 = new Rect(num - 30f, num2 - num4, num3, num4);
		Find.MapConditionManager.DoConditionsUI(rect3);
		num2 -= rect3.height;
		num2 -= 10f;
		Find.LetterStack.LettersOnGUI(num2);
	}
}
