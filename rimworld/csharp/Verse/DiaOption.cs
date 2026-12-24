using System;
using RimWorld;
using UnityEngine;
using Verse.Sound;

namespace Verse;

public class DiaOption
{
	public Layer parentDialog;

	protected string text;

	public DiaNode link;

	public Func<DiaNode> linkLateBind;

	public bool resolveTree;

	public Action action;

	public bool disabled;

	public string disabledReason = string.Empty;

	public bool playClickSound = true;

	protected readonly Color DisabledOptionColor = new Color(1f, 0.5f, 0.5f);

	public static DiaOption DefaultOK
	{
		get
		{
			DiaOption diaOption = new DiaOption("OK".Translate());
			diaOption.resolveTree = true;
			return diaOption;
		}
	}

	protected Dialog_NodeTree OwnerBox => Find.UIMapRoot.layers.FirstLayerOfType<Dialog_NodeTree>();

	public DiaOption()
	{
		text = "OK".Translate();
	}

	public DiaOption(string Text)
	{
		text = Text;
	}

	public DiaOption(DiaOptionDef Def)
	{
		text = Def.Text;
		DiaNodeDef diaNodeDef = Def.RandomLinkNode();
		if (diaNodeDef != null)
		{
			link = new DiaNode(diaNodeDef);
		}
	}

	public void Disable(string newDisabledReason)
	{
		disabled = true;
		disabledReason = newDisabledReason;
	}

	public void OptOnGui(Rect drawRect)
	{
		string text = this.text;
		if (disabled)
		{
			GUI.color = DisabledOptionColor;
			text = text + " (" + disabledReason + ")";
		}
		if (Widgets.TextButtonNaked(drawRect, text))
		{
			Activate();
		}
	}

	protected void Activate()
	{
		if (playClickSound)
		{
			SoundDefOf.PageChange.PlayOneShotOnCamera();
		}
		if (resolveTree)
		{
			parentDialog.Close();
		}
		if (action != null)
		{
			action();
		}
		if (linkLateBind != null)
		{
			OwnerBox.GotoNode(linkLateBind());
		}
		else if (link != null)
		{
			OwnerBox.GotoNode(link);
		}
	}
}
