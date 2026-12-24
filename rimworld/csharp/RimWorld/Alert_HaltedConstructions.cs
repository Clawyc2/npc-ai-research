using System.Collections.Generic;
using System.Linq;
using System.Text;
using Verse;

namespace RimWorld;

public class Alert_HaltedConstructions : Alert
{
	private IEnumerable<Thing> HaltedConstructions
	{
		get
		{
			IEnumerable<Thing> constructions = Find.ListerThings.ThingsInGroup(ThingRequestGroup.Construction);
			foreach (Thing thing in constructions)
			{
				Constructible constructible = thing as Constructible;
				if (GenConstructUtility.MissingNeededResources(constructible).Any())
				{
					yield return thing;
				}
			}
		}
	}

	public override string FullLabel => string.Format("HaltedConstructions".Translate(), GenString.NumberString(HaltedConstructions.Count()));

	public override string FullExplanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			HashSet<string> hashSet = new HashSet<string>();
			foreach (Thing haltedConstruction in HaltedConstructions)
			{
				stringBuilder.Append(haltedConstruction.Label);
				stringBuilder.Append(" - ");
				Constructible c = haltedConstruction as Constructible;
				bool flag = true;
				foreach (ThingDef item in GenConstructUtility.MissingNeededResources(c))
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(item.label);
				}
				hashSet.Add(stringBuilder.ToString());
				stringBuilder.Length = 0;
			}
			foreach (string item2 in hashSet)
			{
				stringBuilder.Append("    ");
				stringBuilder.AppendLine(item2);
			}
			return string.Format("HaltedConstructionsDesc".Translate(), stringBuilder.ToString());
		}
	}

	public override AlertReport Report => HaltedConstructions.FirstOrDefault();

	public Alert_HaltedConstructions()
	{
		priority = AlertPriority.Medium;
	}
}
