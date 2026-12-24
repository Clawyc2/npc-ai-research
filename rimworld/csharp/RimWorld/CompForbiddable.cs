using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld;

public class CompForbiddable : ThingComp
{
	public bool forbidden;

	private static readonly Texture2D ButtonIconForbidden = ContentFinder<Texture2D>.Get("UI/Commands/Forbidden");

	public override void CompExposeData()
	{
		Scribe_Values.LookValue(ref forbidden, "forbidden", defaultValue: false);
	}

	public override void CompDraw()
	{
		if (forbidden)
		{
			OverlayDrawer.DrawOverlay(parent, OverlayTypes.Forbidden);
		}
	}

	public override void CompJustSplitOff(Thing piece)
	{
		piece.SetForbidden(forbidden);
	}

	public override IEnumerable<Command> CompGetCommands()
	{
		Command_Toggle com = new Command_Toggle
		{
			hotKey = KeyCode.F,
			icon = ButtonIconForbidden,
			isActive = () => !forbidden,
			toggleAction = delegate
			{
				forbidden = !forbidden;
				KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.Forbidding, KnowledgeAmount.SpecificInteraction);
			}
		};
		if (forbidden)
		{
			com.defaultDesc = "CommandForbiddenDesc".Translate();
		}
		else
		{
			com.defaultDesc = "CommandNotForbiddenDesc".Translate();
		}
		com.groupKey = 125691;
		com.tutorHighlightTag = "ToggleForbidden";
		yield return com;
	}
}
