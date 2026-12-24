using Verse;
using Verse.Sound;

namespace RimWorld;

public class Jetter : Thing
{
	private enum JetterState
	{
		Resting,
		WickBurning,
		Jetting
	}

	private const int TicksBeforeBeginAccelerate = 25;

	private const int TicksBetweenMoves = 3;

	private JetterState JState;

	private int WickTicksLeft;

	private int TicksUntilMove;

	protected Sustainer wickSoundSustainer;

	protected Sustainer jetSoundSustainer;

	public override void Tick()
	{
		if (JState == JetterState.WickBurning)
		{
			OverlayDrawer.DrawOverlay(this, OverlayTypes.BurningWick);
			WickTicksLeft--;
			if (WickTicksLeft == 0)
			{
				StartJetting();
			}
		}
		else if (JState == JetterState.Jetting)
		{
			TicksUntilMove--;
			if (TicksUntilMove <= 0)
			{
				MoveJetter();
				TicksUntilMove = 3;
			}
		}
	}

	protected override void ApplyDamage(DamageInfo dinfo)
	{
		if (dinfo.Def.harmsHealth && JState == JetterState.Resting)
		{
			StartWick();
		}
	}

	protected void StartWick()
	{
		JState = JetterState.WickBurning;
		WickTicksLeft = 25;
		SoundDef.Named("MetalHitImportant").PlayOneShot(this);
		wickSoundSustainer = SoundDef.Named("HissSmall").TrySpawnSustainer(this);
	}

	protected void StartJetting()
	{
		JState = JetterState.Jetting;
		TicksUntilMove = 3;
		wickSoundSustainer.End();
		wickSoundSustainer = null;
		wickSoundSustainer = SoundDef.Named("HissJet").TrySpawnSustainer(this);
	}

	protected void MoveJetter()
	{
		IntVec3 intVec = base.Position + rotation.FacingSquare;
		if (!intVec.Walkable() || Find.ThingGrid.CellContains(intVec, EntityType.Pawn) || intVec.GetBuilding() != null)
		{
			Destroy();
			GenExplosion.DoExplosion(base.Position, 2.9f, DamageTypeDefOf.Bomb, null);
		}
		else
		{
			base.Position = intVec;
		}
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		base.Destroy(mode);
		if (wickSoundSustainer != null)
		{
			wickSoundSustainer.End();
			wickSoundSustainer = null;
		}
		if (jetSoundSustainer != null)
		{
			jetSoundSustainer.End();
			jetSoundSustainer = null;
		}
	}
}
