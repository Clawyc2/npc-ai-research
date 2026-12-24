using Verse;

namespace RimWorld;

public abstract class StatusLevel : Saveable
{
	public const float MaxLevel = 100f;

	protected Pawn pawn;

	private float CurLevelInt = 50f;

	public float CurLevel
	{
		get
		{
			return CurLevelInt;
		}
		set
		{
			CurLevelInt = value;
			if (CurLevelInt < 0f)
			{
				CurLevelInt = 0f;
			}
			if (CurLevelInt > 100f)
			{
				CurLevelInt = 100f;
			}
		}
	}

	public float PercentFull => CurLevel / 100f;

	public abstract string Label { get; }

	public abstract int RateOfChange { get; }

	protected string TooltipBase => Label + ": " + CurLevel.ToString("##0") + "%";

	public virtual bool ShouldTrySatisfy => false;

	public StatusLevel()
	{
	}

	public StatusLevel(Pawn newPawn)
	{
		pawn = newPawn;
	}

	public virtual void ExposeData()
	{
		Scribe_Values.LookValue(ref CurLevelInt, "curLevel", 0f);
	}

	public abstract void StatusLevelInterval();

	public abstract TipSignal GetTooltip();
}
