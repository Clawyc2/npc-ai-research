using Verse;

namespace RimWorld.SquadAI;

public class TransitionAction_Message : TransitionAction
{
	public string message;

	public MessageSound sound;

	public TransitionAction_Message()
	{
	}

	public TransitionAction_Message(string message)
		: this(message, MessageSound.Standard)
	{
		this.message = message;
	}

	public TransitionAction_Message(string message, MessageSound messageSound)
	{
		this.message = message;
		sound = messageSound;
	}

	public override void DoAction(Transition trans)
	{
		Messages.Message(message, sound);
	}

	public override void ExposeData()
	{
		Scribe_Values.LookValue(ref message, "message");
		Scribe_Values.LookValue(ref sound, "sound", MessageSound.Silent);
	}
}
