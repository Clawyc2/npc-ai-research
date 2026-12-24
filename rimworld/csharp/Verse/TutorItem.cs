using System.Collections.Generic;

namespace Verse;

public abstract class TutorItem
{
	protected List<ConceptDef> showSignalsList = new List<ConceptDef>();

	public virtual bool Relevant => true;

	public abstract void TutorItemOnGUI();

	public bool ShowOnSignal(ConceptDef signal)
	{
		if (showSignalsList.Contains(signal))
		{
			return true;
		}
		return false;
	}
}
