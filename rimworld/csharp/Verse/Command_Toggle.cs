using System;
using RimWorld;
using UnityEngine;

namespace Verse;

public class Command_Toggle : Command
{
	public Func<bool> isActive;

	public Action toggleAction;

	public SoundDef turnOnSound = SoundDefOf.CheckboxTurnedOn;

	public SoundDef turnOffSound = SoundDefOf.CheckboxTurnedOff;

	public override SoundDef CurActivateSound
	{
		get
		{
			if (isActive())
			{
				return turnOffSound;
			}
			return turnOnSound;
		}
	}

	public override void Activate()
	{
		base.Activate();
		toggleAction();
	}

	public override ButtonState DoButton(Vector2 loc)
	{
		ButtonState result = base.DoButton(loc);
		Rect rect = new Rect(loc.x, loc.y, 75f, 75f);
		Rect position = new Rect(rect.x + rect.width - 24f, rect.y, 24f, 24f);
		Texture2D image = ((!isActive()) ? Widgets.CheckboxOffTex : Widgets.CheckboxOnTex);
		GUI.DrawTexture(position, image);
		return result;
	}

	public override bool InheritMultiselectClicksFrom(Command other)
	{
		if (other is Command_Toggle command_Toggle)
		{
			return command_Toggle.isActive() == isActive();
		}
		return false;
	}
}
