using Verse.Sound;

namespace Verse;

public class SubEffecter_SoundTriggered : SubEffecter
{
	public SubEffecter_SoundTriggered(SubEffecterDef def)
		: base(def)
	{
	}

	public override void SubTrigger(Thing A, Thing B)
	{
		def.soundDef.PlayOneShot(A.Position);
	}
}
