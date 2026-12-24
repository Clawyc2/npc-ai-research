using System.Collections.Generic;
using System.Text;
using Verse;

namespace RimWorld;

public class StatusLevel_Rest : StatusLevel
{
	public const float BaseRestGainPerTick = 0.0125f;

	private const float BaseRestFallPerTick = 0.0026f;

	private const int RecentLevelsQueueLength = 20;

	private Queue<float> recentLevels = new Queue<float>();

	public override string Label => "Rest".Translate();

	public override bool ShouldTrySatisfy
	{
		get
		{
			if (SkyManager.curSkyGlowPercent < 0.1f)
			{
				return base.CurLevel < 70f;
			}
			return CurFatigueLevel >= FatigueLevel.VeryTired;
		}
	}

	public FatigueLevel CurFatigueLevel
	{
		get
		{
			if (base.CurLevel < 0.01f)
			{
				return FatigueLevel.Exhausted;
			}
			if (base.CurLevel < 20f)
			{
				return FatigueLevel.VeryTired;
			}
			if (base.CurLevel < 30f)
			{
				return FatigueLevel.Tired;
			}
			return FatigueLevel.Rested;
		}
	}

	public float RestFallPerTick => CurFatigueLevel switch
	{
		FatigueLevel.Rested => 0.0026f, 
		FatigueLevel.Tired => 0.0013f, 
		FatigueLevel.VeryTired => 0.00065f, 
		FatigueLevel.Exhausted => 0.00039000003f, 
		_ => 999f, 
	};

	public override int RateOfChange
	{
		get
		{
			if (recentLevels.Count == 0)
			{
				return 0;
			}
			float num = base.CurLevel - recentLevels.Peek();
			if (num > 0.03f)
			{
				return 2;
			}
			if (num < -0.03f)
			{
				return -1;
			}
			return 0;
		}
	}

	public StatusLevel_Rest(Pawn pawn)
		: base(pawn)
	{
		base.CurLevel = 80f;
	}

	public override void StatusLevelInterval()
	{
		base.CurLevel -= RestFallPerTick;
		recentLevels.Enqueue(base.CurLevel);
		if (recentLevels.Count > 20)
		{
			recentLevels.Dequeue();
		}
	}

	public void TickResting(float RestEffectiveness)
	{
		base.CurLevel += 0.0125f * RestEffectiveness;
		if (base.CurLevel > 100f)
		{
			base.CurLevel = 100f;
		}
	}

	public override TipSignal GetTooltip()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.TooltipBase);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine();
		stringBuilder.Append("RestTip".Translate());
		return new TipSignal(stringBuilder.ToString(), 11721);
	}
}
