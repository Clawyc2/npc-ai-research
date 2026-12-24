using RimWorld;
using UnityEngine;

namespace Verse;

public class Pawn_DrawTracker
{
	private const float MeleeJitterDistance = 0.5f;

	private Pawn pawn;

	public PawnTweener tweener;

	private JitterHandler jitterer;

	private PawnLeaner leaner;

	public PawnRotator rotator;

	public PawnRenderer renderer;

	public PawnUIOverlay ui;

	private PawnFootprintMaker footprintMaker;

	public Vector3 DrawPos
	{
		get
		{
			Vector3 tweenedPos = tweener.TweenedPos;
			tweenedPos += jitterer.CurrentJitterOffset;
			tweenedPos += leaner.LeanOffset;
			tweenedPos.y = pawn.def.altitude;
			return tweenedPos;
		}
	}

	public Pawn_DrawTracker(Pawn pawn)
	{
		this.pawn = pawn;
		tweener = new PawnTweener(pawn);
		jitterer = new JitterHandler();
		leaner = new PawnLeaner(pawn);
		rotator = new PawnRotator(pawn);
		renderer = new PawnRenderer(pawn);
		ui = new PawnUIOverlay(pawn);
		footprintMaker = new PawnFootprintMaker(pawn);
	}

	public void DrawTrackerTick()
	{
		jitterer.JitterHandlerTick();
		tweener.TweenerTick();
		if (footprintMaker != null)
		{
			footprintMaker.FootprintMakerTick();
		}
		leaner.LeanerTick();
		rotator.PawnRotatorTick();
		renderer.RendererTick();
	}

	public void Notify_Spawned()
	{
		tweener.ResetToPosition();
	}

	public void Notify_WarmingCastAlongLine(ShootLine newShootLine, IntVec3 ShootPosition)
	{
		leaner.Notify_WarmingCastAlongLine(newShootLine, ShootPosition);
	}

	public void Notify_DamageApplied(DamageInfo dinfo)
	{
		if (!pawn.Destroyed)
		{
			jitterer.Notify_DamageApplied(dinfo);
			renderer.Notify_DamageApplied(dinfo);
		}
	}

	public void Notify_MeleeAttackOn(Thing Target)
	{
		if (Target.Position != pawn.Position)
		{
			jitterer.AddOffset(0.5f, (Target.Position - pawn.Position).AngleFlat);
		}
	}

	public void Notify_DebugAffected()
	{
		for (int i = 0; i < 10; i++)
		{
			MoteMaker.ThrowAirPuffUp(pawn.DrawPos, AltitudeLayer.PawnState);
		}
		jitterer.AddOffset(0.05f, Rand.Range(0, 360));
	}
}
