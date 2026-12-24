using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Tradeable_Pawn : Tradeable
{
	private const float BasePawnPrice = 60f;

	private const float XpPerDollar = 320f;

	private const float HealthPriceImportance = 0.2f;

	private const float OldInjuriesPriceImportance = 0.35f;

	private const float MaxOldInjuriesDamage = 25f;

	private Pawn ThingPawn => thing as Pawn;

	public override string Label => ThingPawn.Nickname;

	public override float BasePrice
	{
		get
		{
			float num = 60f;
			foreach (SkillRecord skill in ThingPawn.skills.skills)
			{
				num += skill.XpTotalEarned / 320f;
			}
			float num2 = (from x in ThingPawn.healthTracker.bodyModel.GetInjuries()
				where x.isOld
				select x).Sum((Injury x) => x.damage);
			float num3 = 1f - Mathf.Clamp(num2 / 25f, 0f, 1f);
			return num * (0.45000002f + 0.2f * (float)(ThingPawn.healthTracker.Health / ThingPawn.healthTracker.MaxHealth) + 0.35f * num3);
		}
	}

	public override string InfoStringShort => ThingPawn.story.adulthood.title;

	public override Layer NewInfoDialog => new Dialog_PawnCard(ThingPawn);

	public Tradeable_Pawn(Pawn pawn, TradeStatus status)
		: base(pawn, status)
	{
	}

	protected override void Launch()
	{
		Pawn pawn = (Pawn)thing;
		pawn.PreSold();
		base.Launch();
		foreach (Pawn colonistsAndPrisoner in Find.ListerPawns.ColonistsAndPrisoners)
		{
			colonistsAndPrisoner.psychology.thoughts.TryGainThought(ThoughtDef.Named("KnowPrisonerSold"));
		}
	}

	protected override void Drop()
	{
		base.Drop();
		((Pawn)thing).ChangePawnFactionTo(Faction.OfColony);
	}
}
