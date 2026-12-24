using System.Linq;
using Verse;

namespace RimWorld;

public class IncidentWorker_MiracleHeal : IncidentWorker
{
	public override bool StorytellerCanUseNow()
	{
		return Find.ListerPawns.FreeColonists.Where((Pawn col) => col.Incapacitated).Any();
	}

	public override bool TryExecute(IncidentParms parms)
	{
		if (Find.ListerPawns.FreeColonists.Where((Pawn col) => col.Incapacitated).TryRandomElement(out var foundItem))
		{
			int amount = 999;
			for (int i = 0; i < 10; i++)
			{
				if (!foundItem.healthTracker.bodyModel.GetNaturallyHealedInjuredParts().Any())
				{
					break;
				}
				BodyPartDamageInfo value = new BodyPartDamageInfo(foundItem.healthTracker.bodyModel.GetNaturallyHealedInjuredParts().First(), canMissBodyPart: false, (InjuryDef)null);
				foundItem.TakeDamage(new DamageInfo(DamageTypeDefOf.Healing, amount, null, value));
			}
			Find.History.AddGameEvent("MiracleHeal".Translate(foundItem.Name.nick), GameEventType.BadNonUrgent, sendLetter: true, foundItem, string.Empty);
			return true;
		}
		return true;
	}
}
