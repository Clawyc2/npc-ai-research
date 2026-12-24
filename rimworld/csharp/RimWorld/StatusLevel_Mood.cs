using System.Text;
using UnityEngine;
using Verse;

namespace RimWorld;

public class StatusLevel_Mood : StatusLevel
{
	public const float ApproachAverageTightness = 0.00025f;

	private const float RateOfChangeDisplayMultiplier = 700f;

	private const float BaseMood = 50f;

	protected ThoughtEffectType effectType;

	public override string Label => "Mood".Translate();

	public override int RateOfChange => (int)(ChangeThisTick * 700f);

	public float ThoughtsTotal
	{
		get
		{
			float num = 50f;
			foreach (ThoughtDef distinctThoughtDef in pawn.psychology.thoughts.DistinctThoughtDefs)
			{
				num += pawn.psychology.thoughts.EffectOfThoughtGroup(distinctThoughtDef, effectType);
			}
			return Mathf.Clamp(num, 0f, 100f);
		}
	}

	private float ChangeThisTick => (ThoughtsTotal - base.CurLevel) * 0.00025f;

	public StatusLevel_Mood(Pawn pawn)
		: base(pawn)
	{
		effectType = ThoughtEffectType.Mood;
	}

	public override void StatusLevelInterval()
	{
		base.CurLevel += ChangeThisTick * 150f;
	}

	public override TipSignal GetTooltip()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(base.TooltipBase);
		stringBuilder.AppendLine("MentalBreakThreshold".Translate() + ": " + (pawn.psychology.MentalBreakThreshold / 100f).ToStringPercent());
		stringBuilder.AppendLine();
		stringBuilder.Append("MoodTip".Translate());
		return new TipSignal(stringBuilder.ToString(), 17203);
	}
}
