using UnityEngine;
using Verse;
using Verse.AI;

namespace RimWorld;

public class VerbTargeter
{
	public Verb targetingVerb;

	private bool resolvingTargetClick;

	public void TargeterOnGUI()
	{
		if (targetingVerb != null && (Find.Selector.NumSelected != 1 || targetingVerb.owner != Find.Selector.SingleSelectedThing || targetingVerb.owner.Destroyed))
		{
			targetingVerb = null;
		}
		if (Event.current.type == EventType.MouseDown)
		{
			if (Event.current.button == 0 && targetingVerb != null)
			{
				if (targetingVerb.OwnerIsPawn)
				{
					if (GenUI.TryGetClickTargetUnderMouse(targetingVerb.verbProps.targetParams, out var pack))
					{
						JobDef jDef = ((!targetingVerb.verbProps.ai_IsWeapon) ? JobDefOf.UseVerbOnThing : JobDefOf.AttackStatic);
						Job job = new Job(jDef);
						job.verbToUse = targetingVerb;
						job.targetA = pack;
						targetingVerb.OwnerPawn.playerController.TakeOrderedJob(job);
					}
				}
				else
				{
					if (!GenUI.TryGetClickTargetUnderMouse(targetingVerb.verbProps.targetParams, out var pack2))
					{
						pack2 = Gen.MouseWorldCell();
					}
					((Building_Turret)targetingVerb.owner).OrderAttack(pack2);
				}
				targetingVerb = null;
				resolvingTargetClick = true;
				Event.current.Use();
			}
			if (Event.current.button == 1 && targetingVerb != null)
			{
				targetingVerb = null;
				Event.current.Use();
			}
		}
		if (Event.current.type == EventType.MouseUp && resolvingTargetClick)
		{
			resolvingTargetClick = false;
			Event.current.Use();
		}
		if (targetingVerb != null)
		{
			targetingVerb.DrawTargetingGUI_OnGUI();
		}
	}

	public void TargeterUpdate()
	{
		if (targetingVerb != null)
		{
			targetingVerb.DrawTargetingGUI_Update();
		}
	}

	public void VerbCommandStart(Verb verb)
	{
		if (verb.verbProps.targetable)
		{
			targetingVerb = verb;
			return;
		}
		Job job = new Job(JobDefOf.UseVerbOnThing);
		job.verbToUse = verb;
		verb.OwnerPawn.jobs.StartJob(job);
	}
}
