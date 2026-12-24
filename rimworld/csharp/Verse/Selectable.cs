using System.Collections.Generic;

namespace Verse;

public interface Selectable
{
	IEnumerable<Command> GetCommands();
}
