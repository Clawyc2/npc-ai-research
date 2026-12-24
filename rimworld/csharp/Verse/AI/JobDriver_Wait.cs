using System.Collections.Generic;
using RimWorld;

namespace Verse.AI;

public class JobDriver_Wait : JobDriver
{
	private const int TargetSearchInterval = 4;

	public JobDriver_Wait(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return new Toil
		{
			initAction = delegate
			{
				Find.PawnDestinationManager.ReserveDestinationFor(pawn, pawn.Position);
				pawn.pather.StopDead();
			},
			tickAction = delegate
			{
				if ((Find.TickManager.tickCount + base.pawn.thingIDNumber) % 4 == 0 && (base.pawn.story == null || !base.pawn.story.WorkTagIsDisabled(WorkTags.Violent)))
				{
					bool flag = base.pawn.RaceProps.humanoid && base.pawn.Faction == Faction.OfColony;
					foreach (IntVec3 item in base.pawn.Position.AdjacentSquares8WayAndInside())
					{
						Fire fire = null;
						foreach (Thing item2 in Find.ThingGrid.ThingsAt(item))
						{
							if (item2 is Pawn pawn && base.pawn.HostileTo(pawn) && !pawn.Incapacitated)
							{
								base.pawn.natives.TryMeleeAttack(pawn);
								return;
							}
							if (flag && item2 is Fire fire2 && fire == null)
							{
								fire = fire2;
							}
						}
						if (flag && fire != null)
						{
							base.pawn.natives.TryBeatFire(fire);
						}
					}
					if (base.pawn.equipment != null && base.pawn.equipment.primary != null)
					{
						Thing thing = GenAI.BestShootTargetFromCurrentPosition(base.pawn.Position, base.pawn, null, base.pawn.equipment.primary.verb.verbProps.range, base.pawn.equipment.primary.verb.verbProps.minRange, needsLOS: true, !base.pawn.equipment.primary.def.verb.ai_IsIncendiary);
						if (thing != null)
						{
							base.pawn.equipment.TryStartAttack(thing);
						}
					}
				}
			},
			defaultCompleteMode = ToilCompleteMode.Never
		};
	}
}
