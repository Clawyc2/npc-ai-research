using Verse;

namespace RimWorld;

public class CompPowerBattery : CompPower
{
	private float storedEnergy;

	public float AmountCanAccept => (def.storedEnergyMax - storedEnergy) / def.efficiency;

	public float StoredEnergy => storedEnergy;

	public override void CompExposeData()
	{
		base.CompExposeData();
		Scribe_Values.LookValue(ref storedEnergy, "storedPower", 0f);
		if (storedEnergy > def.storedEnergyMax)
		{
			storedEnergy = def.storedEnergyMax;
		}
	}

	public void AddEnergy(float amount)
	{
		if (amount < 0f)
		{
			Log.Error("Cannot add negative energy " + amount);
			return;
		}
		amount *= def.efficiency;
		storedEnergy += amount;
	}

	public void DrawPower(float amount)
	{
		storedEnergy -= amount;
		if (storedEnergy < 0f)
		{
			Log.Error("Drawing power we don't have from " + parent);
			storedEnergy = 0f;
		}
	}

	public override string CompInspectString()
	{
		string text = "PowerBatteryStored".Translate() + ": " + storedEnergy.ToString("F0") + " / " + def.storedEnergyMax.ToString("F0") + " Wd";
		string text2 = text;
		text = text2 + "\n" + "PowerBatteryEfficiency".Translate() + ": " + (def.efficiency * 100f).ToString("F0") + "%";
		return text + "\n" + base.CompInspectString();
	}
}
