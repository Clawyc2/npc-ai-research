using RimWorld;

namespace VerseBase;

public class RootEntry : Root
{
	protected override void Update()
	{
		base.Update();
		MusicManagerEntry.MusicManagerEntryUpdate();
	}
}
