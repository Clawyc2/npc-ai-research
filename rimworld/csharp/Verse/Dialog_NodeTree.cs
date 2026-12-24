using UnityEngine;

namespace Verse;

public class Dialog_NodeTree : Layer
{
	private const int OptionHeight = 31;

	private Vector2 scrollPosition;

	protected DiaNode curNode;

	public Dialog_NodeTree(DiaNode nodeRoot)
	{
		GotoNode(nodeRoot);
		SetCentered(620f, 480f);
		category = LayerCategory.GameDialog;
		absorbAllInput = true;
		forcePause = true;
	}

	protected override void OnPreClose()
	{
		base.OnPreClose();
		curNode.PreClose();
	}

	protected override void FillWindow(Rect inRect)
	{
		DrawNode(inRect.AtZero());
	}

	protected void DrawNode(Rect drawRect)
	{
		GUI.BeginGroup(drawRect);
		Text.Font = GameFont.Small;
		int num = Mathf.Max(3, curNode.options.Count);
		float num2 = drawRect.height - (float)(31 * num);
		Rect outRect = new Rect(0f, 0f, drawRect.width, num2 - 8f);
		float width = drawRect.width - 16f;
		Rect rect = new Rect(0f, 0f, width, Text.CalcHeight(curNode.text, width));
		scrollPosition = Widgets.BeginScrollView(outRect, scrollPosition, rect);
		Widgets.Label(rect, curNode.text);
		Widgets.EndScrollView();
		foreach (DiaOption option in curNode.options)
		{
			option.OptOnGui(new Rect(15f, num2, drawRect.width - 30f, 31f));
			num2 += 31f;
		}
		GUI.EndGroup();
	}

	public void GotoNode(DiaNode node)
	{
		foreach (DiaOption option in node.options)
		{
			option.parentDialog = this;
		}
		curNode = node;
	}

	public static Layer SimpleNotifyDialog(string msg)
	{
		DiaNode diaNode = new DiaNode(msg);
		diaNode.options.Add(new DiaOption("OK".Translate()));
		diaNode.options[0].resolveTree = true;
		return new Dialog_NodeTree(diaNode);
	}
}
