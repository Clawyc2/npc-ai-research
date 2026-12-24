using Verse;
using Verse.Sound;

namespace RimWorld;

public class MapAmbientSound
{
	public MapAmbientSound()
	{
		SoundDef.Named("AmbientAltitudeWind").TrySpawnSustainer(SoundInfo.OnCamera());
		foreach (SoundDef ambientSound in Find.Map.Biome.ambientSounds)
		{
			ambientSound.TrySpawnSustainer(SoundInfo.OnCamera());
		}
	}
}
