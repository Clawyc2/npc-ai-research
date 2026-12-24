using UnityEngine;

namespace Verse;

internal class EditWindow_DefEditor : EditWindow
{
	private const float TopAreaHeight = 16f;

	private const float ExtraScrollHeight = 200f;

	public Def def;

	private float viewHeight;

	private Vector2 scrollPosition = default(Vector2);

	private float labelColumnWidth = 140f;

	public override string Title => def.ToString();

	public EditWindow_DefEditor(Def def)
	{
		this.def = def;
		SetCentered(400f, 600f);
	}

	protected override void FillWindow(Rect inRect)
	{
		if (Event.current.type == EventType.KeyDown && (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter || Event.current.keyCode == KeyCode.Escape))
		{
			GUI.FocusControl(string.Empty);
		}
		Rect position = new Rect(0f, 0f, inRect.width, 16f);
		labelColumnWidth = GUI.HorizontalSlider(position, labelColumnWidth, 0f, inRect.width);
		Rect outRect = inRect.AtZero();
		outRect.yMin += 16f;
		Rect rect = new Rect(0f, 0f, outRect.width - 16f, viewHeight);
		scrollPosition = Widgets.BeginScrollView(outRect, scrollPosition, rect);
		Listing_DefTree listing_DefTree = new Listing_DefTree(rect, labelColumnWidth);
		EditTreeNode node = EditTreeManager.RootOf(def);
		listing_DefTree.DoContentLines(node);
		listing_DefTree.End();
		if (Event.current.type == EventType.Layout)
		{
			viewHeight = listing_DefTree.CurHeight + 200f;
		}
		Widgets.EndScrollView();
	}
}
