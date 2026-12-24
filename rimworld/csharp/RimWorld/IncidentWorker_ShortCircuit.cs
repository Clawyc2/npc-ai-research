using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Verse;

namespace RimWorld;

public class IncidentWorker_ShortCircuit : IncidentWorker
{
	private IEnumerable<Building_Battery> FullBatteries()
	{
		return from Building_Battery bat in Find.ListerBuildings.AllBuildingsColonistOfType(EntityType.Building_Battery)
			where bat.GetComp<CompPowerBattery>().StoredEnergy > 50f
			select bat;
	}

	public override bool StorytellerCanUseNow()
	{
		return FullBatteries().Any();
	}

	public override bool TryExecute(IncidentParms parms)
	{
		List<Building_Battery> list = FullBatteries().ToList();
		if (list.Count() == 0)
		{
			return false;
		}
		PowerNet powerNet = list.RandomListElement().PowerComp.PowerNet;
		List<CompPower> list2 = powerNet.transmitters.Where((CompPower trans) => trans.parent.def.eType == EntityType.Building_PowerConduit || trans.parent.def.eType == EntityType.Wall).ToList();
		if (list2.Count == 0)
		{
			return false;
		}
		float num = 0f;
		foreach (CompPowerBattery batteryComp in powerNet.batteryComps)
		{
			num += batteryComp.StoredEnergy;
			batteryComp.DrawPower(batteryComp.StoredEnergy);
		}
		float num2 = Mathf.Sqrt(num) * 0.05f;
		if (num2 > 14.9f)
		{
			num2 = 14.9f;
		}
		Thing parent = list2.RandomListElement().parent;
		GenExplosion.DoExplosion(parent.Position, num2, DamageTypeDefOf.Flame, null);
		if (num2 > 3.5f)
		{
			GenExplosion.DoExplosion(parent.Position, num2 * 0.3f, DamageTypeDefOf.Bomb, null);
		}
		parent.TakeDamage(new DamageInfo(DamageTypeDefOf.Bomb, 200, null));
		string text = "a thing";
		if (parent.def.eType == EntityType.Building_PowerConduit)
		{
			text = "AnElectricalConduit".Translate();
		}
		else if (parent.def.eType == EntityType.Wall)
		{
			text = "AWallsPowerConduit".Translate();
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ShortCircuit".Translate(text, num));
		if (num2 > 5f)
		{
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.Append("ShortCircuitWasLarge".Translate());
		}
		if (num2 > 8f)
		{
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.Append("ShortCircuitWasHuge".Translate());
		}
		Find.History.AddGameEvent(stringBuilder.ToString(), GameEventType.BadNonUrgent, sendLetter: true, parent.Position, string.Empty);
		return true;
	}
}
