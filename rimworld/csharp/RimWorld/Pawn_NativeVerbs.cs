using System;
using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class Pawn_NativeVerbs
{
	private Pawn pawn;

	private Dictionary<MeleeAttackMode, Verb_MeleeAttack> meleeVerbs;

	private Verb_BeatFire beatFireVerb;

	private Verb_Ignite igniteVerb;

	public Pawn_NativeVerbs(Pawn pawn)
	{
		this.pawn = pawn;
		meleeVerbs = new Dictionary<MeleeAttackMode, Verb_MeleeAttack>();
		foreach (object value2 in Enum.GetValues(typeof(MeleeAttackMode)))
		{
			Verb_MeleeAttack value = new Verb_MeleeAttack((MeleeAttackMode)(int)value2)
			{
				owner = pawn
			};
			meleeVerbs.Add((MeleeAttackMode)(int)value2, value);
		}
		beatFireVerb = new Verb_BeatFire();
		beatFireVerb.owner = pawn;
		igniteVerb = new Verb_Ignite();
		igniteVerb.owner = pawn;
	}

	public Verb_MeleeAttack MeleeVerb(MeleeAttackMode mode)
	{
		return meleeVerbs[mode];
	}

	public bool CanTouch(Thing target)
	{
		return pawn.Position.AdjacentTo8WayOrInside(target);
	}

	public bool TryMeleeAttack(Thing target)
	{
		return TryMeleeAttack(target, MeleeAttackMode.Lethal);
	}

	public bool TryMeleeAttack(Thing target, MeleeAttackMode mode)
	{
		if (pawn.stances.FullBodyBusy)
		{
			return false;
		}
		return meleeVerbs[mode].TryStartCastOn(target);
	}

	public bool TryIgnite(Thing target)
	{
		if (pawn.stances.FullBodyBusy)
		{
			return false;
		}
		return igniteVerb.TryStartCastOn(target);
	}

	public bool TryBeatFire(Fire targetFire)
	{
		if (pawn.stances.FullBodyBusy)
		{
			return false;
		}
		return beatFireVerb.TryStartCastOn(targetFire);
	}
}
