using Verse;

namespace RimWorld;

public class IncidentWorker
{
	public virtual bool StorytellerCanUseNow()
	{
		return true;
	}

	public virtual bool TryExecute(IncidentParms parms)
	{
		Log.Error("Unimplemented incident " + this);
		return false;
	}
}
