namespace Verse;

public static class EffectivenessLevelUtility
{
	public static string Label(this EffectivenessLevel eff)
	{
		return eff switch
		{
			EffectivenessLevel.Full => "EffectivenessFull".Translate(), 
			EffectivenessLevel.Reduced => "EffectivenessReduced".Translate(), 
			EffectivenessLevel.Impaired => "EffectivenessImpaired".Translate(), 
			EffectivenessLevel.Incapacitated => "EffectivenessIncapacitated".Translate(), 
			_ => "Unknown", 
		};
	}
}
