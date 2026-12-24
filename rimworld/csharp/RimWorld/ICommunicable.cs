using Verse;

namespace RimWorld;

public interface ICommunicable
{
	string GetLabel();

	string GetInfoText();

	void TryOpenComms(Pawn negotiator);
}
