using System;

namespace Verse.AI;

public interface JobEndable
{
	Pawn GetActor();

	void AddEndCondition(Func<JobCondition> newEndCondition);
}
