using Verse;

namespace RimWorld;

public abstract class Building_Turret : Building
{
	private const float SightRadiusTurret = 13.4f;

	private const int EMPAdaptationTicksDuration = 1600;

	protected StunHandler stunner;

	protected TargetPack forcedTarget = TargetPack.Invalid;

	public abstract TargetPack CurrentTarget { get; }

	public Building_Turret()
	{
		stunner = new StunHandler(this, 1600);
	}

	public override void Tick()
	{
		base.Tick();
		stunner.StunHandlerTick();
	}

	public override void ExposeData()
	{
		base.ExposeData();
	}

	protected override void ApplyDamage(DamageInfo dinfo)
	{
		stunner.Notify_DamageApplied(dinfo, affectedByEMP: true);
		base.ApplyDamage(dinfo);
	}

	public abstract void OrderAttack(TargetPack targ);
}
