using System;
using RimWorld;
using Verse.Sound;

namespace Verse;

public class FloatMenuOption
{
	public string label;

	public Action action;

	public MenuOptionPriority priority = MenuOptionPriority.Medium;

	public bool autoTakeable;

	public bool Disabled => action == null;

	public FloatMenuOption()
	{
	}

	public FloatMenuOption(string label, Action action)
		: this()
	{
		this.label = label;
		this.action = action;
	}

	public FloatMenuOption(string label, Action action, MenuOptionPriority priority)
		: this(label, action)
	{
		this.priority = priority;
	}

	public void Chosen(bool colonistOrdering)
	{
		if (!Disabled)
		{
			if (action != null)
			{
				if (colonistOrdering)
				{
					SoundDefOf.ColonistOrdered.PlayOneShotOnCamera();
				}
				action();
			}
		}
		else
		{
			SoundDefOf.ClickReject.PlayOneShotOnCamera();
		}
	}

	public override string ToString()
	{
		return "Option(" + label + ")";
	}
}
