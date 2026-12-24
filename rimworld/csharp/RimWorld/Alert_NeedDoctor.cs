using System.Collections.Generic;
using System.Linq;
using System.Text;
using Verse;

namespace RimWorld;

public class Alert_NeedDoctor : Alert
{
	private IEnumerable<Pawn> Patients
	{
		get
		{
			foreach (Pawn p in Find.ListerPawns.FreeColonists)
			{
				if ((p.Incapacitated && p.food.Food.CurHungerLevel < HungerLevel.Fed && p.IsInBed()) || p.healthTracker.CanApplyMedicine)
				{
					yield return p;
				}
			}
		}
	}

	public override string FullExplanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Pawn patient in Patients)
			{
				stringBuilder.AppendLine("    " + patient.Nickname);
			}
			return string.Format("NeedDoctorDesc".Translate(), stringBuilder.ToString());
		}
	}

	public override AlertReport Report
	{
		get
		{
			foreach (Pawn freeColonist in Find.ListerPawns.FreeColonists)
			{
				if (!freeColonist.Incapacitated && freeColonist.playerController != null && freeColonist.workSettings.WorkIsActive(WorkTypeDefOf.Doctor))
				{
					return AlertReport.Inactive;
				}
			}
			Pawn pawn = Patients.FirstOrDefault();
			if (pawn == null)
			{
				return false;
			}
			return AlertReport.CulpritIs(pawn);
		}
	}

	public Alert_NeedDoctor()
	{
		priority = AlertPriority.High;
		baseLabel = "NeedDoctor".Translate();
	}
}
