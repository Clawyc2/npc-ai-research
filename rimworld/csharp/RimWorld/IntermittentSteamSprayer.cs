using Verse;

namespace RimWorld;

public class IntermittentSteamSprayer
{
	private const int MinTicksBetweenSprays = 500;

	private const int MaxTicksBetweenSprays = 2000;

	private const int MinSprayDuration = 200;

	private const int MaxSprayDuration = 500;

	private const float SprayThickness = 0.6f;

	private Thing parent;

	private int ticksUntilSpray = 500;

	private int sprayTicksLeft;

	public IntermittentSteamSprayer(Thing parent)
	{
		this.parent = parent;
	}

	public void SteamSprayerTick()
	{
		if (sprayTicksLeft > 0)
		{
			sprayTicksLeft--;
			if (Rand.Value < 0.6f)
			{
				MoteMaker.ThrowAirPuffUp(parent.TrueCenter(), AltitudeLayer.Projectile);
			}
			if (sprayTicksLeft <= 0)
			{
				ticksUntilSpray = Rand.RangeInclusive(500, 2000);
			}
		}
		else
		{
			ticksUntilSpray--;
			if (ticksUntilSpray <= 0)
			{
				sprayTicksLeft = Rand.RangeInclusive(200, 500);
			}
		}
	}
}
