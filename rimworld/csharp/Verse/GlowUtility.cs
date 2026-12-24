namespace Verse;

public static class GlowUtility
{
	public static string HumanName(this PsychGlow gl)
	{
		return gl switch
		{
			PsychGlow.Dark => "Dark".Translate(), 
			PsychGlow.Lit => "Lit".Translate(), 
			PsychGlow.Overlit => "LitBrightly".Translate(), 
			_ => "Glow error", 
		};
	}
}
