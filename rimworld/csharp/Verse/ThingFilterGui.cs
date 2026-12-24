using UnityEngine;

namespace Verse;

public static class ThingFilterGui
{
	private const float ExtraViewHeight = 60f;

	private static float viewHeight;

	public static void DoThingFilterConfigWindow(Rect rect, ref Vector2 scrollPosition, ThingFilter allowances, ThingFilter parentAllowances)
	{
		Rect viewRect = new Rect(0f, 0f, rect.width - 16f, viewHeight);
		Widgets.DrawMenuSection(rect);
		scrollPosition = Widgets.BeginScrollView(rect, scrollPosition, viewRect);
		Listing_ThingFilter listing_ThingFilter = new Listing_ThingFilter(new Rect(0f, 0f, 9999f, 9999f), allowances, parentAllowances, 210f);
		ThingCategoryNode node = ThingCategoryNodeDatabase.RootNode;
		if (parentAllowances != null)
		{
			if (parentAllowances.displayRootCategory == null)
			{
				Log.Error("Display root was null.");
				parentAllowances.ResolveReferences();
			}
			node = parentAllowances.displayRootCategory;
		}
		listing_ThingFilter.DoCategoryChildren(node);
		listing_ThingFilter.End();
		float curHeight = listing_ThingFilter.CurHeight;
		if (Event.current.type == EventType.Layout)
		{
			viewHeight = curHeight + 60f;
		}
		Widgets.EndScrollView();
	}
}
