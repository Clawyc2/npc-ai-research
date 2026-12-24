using System;
using System.Collections.Generic;
using RimWorld;
using Verse.Sound;

namespace Verse;

public abstract class Designator : Command
{
	protected bool useMouseIcon;

	public SoundDef dragSound = SoundDefOf.Drag_Standard;

	protected SoundDef designateSucceededSound;

	protected SoundDef designateFailedSound;

	public virtual int DraggableDimensions => 2;

	protected override bool DoTooltip => false;

	public Designator()
	{
		activateSound = SoundDefOf.TickTiny;
	}

	public abstract AcceptanceReport CanDesignateAt(IntVec3 loc);

	public virtual void DesOptionOnGUI()
	{
		if (useMouseIcon)
		{
			GenUI.DrawMouseAttachment(icon, string.Empty);
		}
	}

	public virtual void DesignateAtCells(IEnumerable<IntVec3> cells)
	{
		bool flag = false;
		bool flag2 = false;
		foreach (IntVec3 cell in cells)
		{
			AcceptanceReport acceptanceReport = CanDesignateAt(cell);
			if (acceptanceReport.accepted)
			{
				DesignateAtSingle(cell);
				flag2 = true;
			}
			else if (!flag)
			{
				Messages.Message(acceptanceReport.reasonText, MessageSound.Reject);
				flag = true;
			}
		}
		if (flag2)
		{
			FinalizeDesignationSucceeded();
		}
		else
		{
			FinalizeDesignationFailed();
		}
	}

	public virtual void DesignateAtSingle(IntVec3 c)
	{
		throw new NotImplementedException();
	}

	public virtual void FinalizeDesignationSucceeded()
	{
		if (designateSucceededSound != null)
		{
			designateSucceededSound.PlayOneShotOnCamera();
		}
	}

	public virtual void FinalizeDesignationFailed()
	{
		if (designateFailedSound != null)
		{
			designateFailedSound.PlayOneShotOnCamera();
		}
	}

	public virtual void DesignatorUpdate()
	{
	}

	public virtual void Rotate(RotationDirection RotDir)
	{
	}
}
