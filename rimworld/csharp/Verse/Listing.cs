using UnityEngine;

namespace Verse;

public class Listing
{
	public const float DefaultColumnWidth = 200f;

	protected Rect listingRect;

	protected float curY;

	private float columnWidthInt = 200f;

	public float CurHeight => curY;

	protected float ColumnWidth => Mathf.Min(columnWidthInt, listingRect.width);

	public float OverrideColumnWidth
	{
		set
		{
			columnWidthInt = value;
		}
	}

	public Listing(Rect rect)
	{
		listingRect = rect;
		GUI.BeginGroup(rect);
	}

	public virtual void End()
	{
		GUI.EndGroup();
	}

	public virtual bool DoImageButton(Texture2D tex, float width, float height)
	{
		bool result = Widgets.ImageButton(new Rect(0f, curY, width, height), tex);
		curY += height + 4f;
		return result;
	}
}
