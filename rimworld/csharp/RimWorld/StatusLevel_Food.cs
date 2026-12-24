using System.Text;
using Verse;

namespace RimWorld;

public class StatusLevel_Food : StatusLevel
{
	private const float BaseFoodFallRate = 0.004f;

	private const int TicksBetweenStarveDamage = 1000;

	private const int StarvationDamAmount = 2;

	private int TicksToNextStarveDamage;

	public override string Label => "Food".Translate();

	public override bool ShouldTrySatisfy => CurHungerLevel >= HungerLevel.Hungry;

	public bool Starving => CurHungerLevel == HungerLevel.Starving;

	public bool UrgentlyHungry => CurHungerLevel >= HungerLevel.UrgentlyHungry;

	public bool Hungry => CurHungerLevel == HungerLevel.Hungry;

	public HungerLevel CurHungerLevel
	{
		get
		{
			RaceProperties raceProps = pawn.RaceProps;
			if (base.CurLevel < 0.01f)
			{
				return HungerLevel.Starving;
			}
			if (base.CurLevel < raceProps.FoodLevelWantEat * 0.66666f)
			{
				return HungerLevel.UrgentlyHungry;
			}
			if (base.CurLevel < raceProps.FoodLevelWantEat)
			{
				return HungerLevel.Hungry;
			}
			return HungerLevel.Fed;
		}
	}

	public float FoodFallRate => CurHungerLevel switch
	{
		HungerLevel.Fed => 0.004f * pawn.RaceProps.hungerRate, 
		HungerLevel.Hungry => 0.004f * pawn.RaceProps.hungerRate * 0.5f, 
		HungerLevel.UrgentlyHungry => 0.004f * pawn.RaceProps.hungerRate * 0.25f, 
		HungerLevel.Starving => 0.004f * pawn.RaceProps.hungerRate * 0.15f, 
		_ => 999f, 
	};

	public override int RateOfChange => -1;

	public StatusLevel_Food(Pawn pawn)
		: base(pawn)
	{
		if (pawn.RaceProps.humanoid)
		{
			base.CurLevel = 80f;
		}
		else
		{
			base.CurLevel = Rand.Range(50, 90);
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref TicksToNextStarveDamage, "ticksToNextStarveDamage", 0);
	}

	public override void StatusLevelInterval()
	{
		base.CurLevel -= FoodFallRate;
		if (Starving)
		{
			TicksToNextStarveDamage--;
			if (TicksToNextStarveDamage <= 0)
			{
				BodyPartDamageInfo value = new BodyPartDamageInfo(null, canMissBodyPart: false);
				pawn.TakeDamage(new DamageInfo(DamageTypeDefOf.Starvation, 2, null, value));
				TicksToNextStarveDamage = 1000;
			}
		}
	}

	public void FinishEating(Thing thing)
	{
		if (!thing.EdibleNow)
		{
			Log.Error(string.Concat(pawn, " ate ", thing, " which is not edible now."));
		}
		float nutritionWanted = 100f - base.CurLevel;
		base.CurLevel += thing.Eaten(nutritionWanted, pawn);
		if (pawn.psychology != null && thing.def.food.eatenDirectThought != null)
		{
			pawn.psychology.thoughts.TryGainThought(thing.def.food.eatenDirectThought);
		}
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
		stringBuilder.Append("FoodTip".Translate());
		return new TipSignal(stringBuilder.ToString(), 11721);
	}
}
