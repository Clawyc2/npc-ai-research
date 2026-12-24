using System;
using UnityEngine;

namespace Verse;

public abstract class Dialog_OptionLister : Layer
{
	protected const float ButSpacing = 2f;

	protected Vector2 scrollPosition;

	protected Listing_Standard listing;

	private int numOptions;

	private string filter = string.Empty;

	protected static readonly Vector2 ButSize = new Vector2(230f, 27f);

	protected readonly float ColumnSpacing = 30f;

	protected readonly float SectSpacing = 10f;

	public Dialog_OptionLister()
	{
		SetCentered(900f, 700f);
		category = LayerCategory.Devtool;
		closeOnEscapeKey = true;
		doCloseX = true;
		exclusive = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		filter = Widgets.TextField(new Rect(0f, 0f, 200f, 30f), filter);
		if (Event.current.type == EventType.Layout)
		{
			numOptions = 0;
		}
		Rect outRect = new Rect(inRect);
		outRect.yMin += 35f;
		float num = numOptions * 24 / 4 + 200;
		if (num < outRect.height)
		{
			num = outRect.height;
		}
		Rect rect = new Rect(0f, 0f, outRect.width - 16f, num);
		scrollPosition = Widgets.BeginScrollView(outRect, scrollPosition, rect);
		listing = new Listing_Standard(rect);
		DoListingItems();
		listing.End();
		Widgets.EndScrollView();
	}

	protected abstract void DoListingItems();

	private bool Allowed(string label)
	{
		if (filter == string.Empty)
		{
			return true;
		}
		return label.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	protected void DrawOption(string label, Action action)
	{
		if (Allowed(label))
		{
			if (listing.DoButtonDebugOption(label))
			{
				Close();
				action();
			}
			if (Event.current.type == EventType.Layout)
			{
				numOptions++;
			}
		}
	}

	protected void DrawTool(string label, Action toolAction)
	{
		if (Allowed(label))
		{
			if (listing.DoButtonDebugOption(label))
			{
				Close();
				DebugTools.curTool = new DebugTool(label, toolAction);
			}
			if (Event.current.type == EventType.Layout)
			{
				numOptions++;
			}
		}
	}
}
