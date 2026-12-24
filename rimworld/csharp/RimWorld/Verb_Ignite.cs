using Verse;
using Verse.Sound;

namespace RimWorld;

internal class Verb_Ignite : Verb
{
	private static readonly SoundDef IgniteSound = SoundDef.Named("Interact_Ignite");

	public Verb_Ignite()
	{
		verbProps = NativeVerbPropertiesDatabase.VerbWithID(VerbCategory.Ignite);
	}

	protected override bool TryShotSpecialEffect()
	{
		Thing thing = currentTarget.Thing;
		Pawn ownerPawn = base.OwnerPawn;
		if (ownerPawn.stances.FullBodyBusy)
		{
			return false;
		}
		if (!CanHitTarget(thing))
		{
			Log.Warning(string.Concat(ownerPawn, " ignited fire on ", thing, " from out of position."));
		}
		FireUtility.TryStartFireIn(thing.Position, 0.3f);
		IgniteSound.PlayOneShot(ownerPawn.Position);
		ownerPawn.drawer.Notify_MeleeAttackOn(thing);
		return true;
	}
}
