using Verse;
using Verse.Sound;

namespace RimWorld;

public class Verb_BeatFire : Verb
{
	private static readonly SoundDef BeatFireSound = SoundDef.Named("Interact_BeatFire");

	public Verb_BeatFire()
	{
		verbProps = NativeVerbPropertiesDatabase.VerbWithID(VerbCategory.BeatFire);
	}

	protected override bool TryShotSpecialEffect()
	{
		Fire fire = (Fire)currentTarget.Thing;
		Pawn ownerPawn = base.OwnerPawn;
		if (ownerPawn.stances.FullBodyBusy)
		{
			return false;
		}
		if (!CanHitTarget(fire))
		{
			Log.Warning(string.Concat(ownerPawn, " beat flames ", fire, " from out of position."));
		}
		fire.TakeDamage(new DamageInfo(DamageTypeDefOf.Extinguish, 30, owner));
		if (fire.parent is Pawn pawn)
		{
			BodyPartDamageInfo value = new BodyPartDamageInfo(null, BodyPartDepth.Outside);
			pawn.TakeDamage(new DamageInfo(DamageTypeDefOf.Stun, 10, owner, value));
		}
		BeatFireSound.PlayOneShot(ownerPawn.Position);
		ownerPawn.drawer.Notify_MeleeAttackOn(fire);
		return true;
	}
}
