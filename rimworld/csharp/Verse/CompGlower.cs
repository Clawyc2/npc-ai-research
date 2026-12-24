using System;

namespace Verse;

public class CompGlower : ThingComp
{
	private bool glowOnInt;

	public bool Lit
	{
		get
		{
			return glowOnInt;
		}
		set
		{
			if (glowOnInt != value)
			{
				glowOnInt = value;
				if (!value)
				{
					Find.MapDrawer.MapChanged(parent.Position, MapChangeType.Things);
					Find.GlowGrid.DeRegisterGlower(this);
				}
				else
				{
					Find.MapDrawer.MapChanged(parent.Position, MapChangeType.Things);
					Find.GlowGrid.RegisterGlower(this);
				}
			}
		}
	}

	public int RadiusIntCeiling => (int)Math.Ceiling(def.glowRadius);

	public override void CompSpawnSetup()
	{
		if (Lit)
		{
			Find.GlowGrid.RegisterGlower(this);
		}
	}

	public override void ReceiveCompSignal(string signal)
	{
		if (signal == "PowerTurnedOn")
		{
			Lit = true;
		}
		else if (signal == "PowerTurnedOff")
		{
			Lit = false;
		}
	}

	public override void CompExposeData()
	{
		Scribe_Values.LookValue(ref glowOnInt, "glowOn", defaultValue: false);
	}

	public override void CompDestroy(DestroyMode mode = DestroyMode.Vanish)
	{
		base.CompDestroy(mode);
		Lit = false;
	}
}
