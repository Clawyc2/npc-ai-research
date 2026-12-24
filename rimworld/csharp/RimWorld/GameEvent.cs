using System.Text;
using Verse;

namespace RimWorld;

public class GameEvent : Saveable
{
	public int ticks;

	public string text = "No text.";

	public GameEventType type;

	public string debugText = string.Empty;

	public string FullText
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (Prefs.DevMode)
			{
				stringBuilder.AppendLine("Day " + ticks.TicksToDays().ToString("F2") + ":");
			}
			stringBuilder.Append(text);
			if (Prefs.DevMode && debugText.Length != 0)
			{
				stringBuilder.Append("\n---\n");
				stringBuilder.Append(debugText);
			}
			return stringBuilder.ToString();
		}
	}

	public GameEvent()
	{
	}

	public GameEvent(int ticks, string text, GameEventType type, string additionalInfo = "")
	{
		this.ticks = ticks;
		this.text = text;
		this.type = type;
		debugText = additionalInfo;
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref ticks, "ticks", 0);
		Scribe_Values.LookValue(ref text, "text");
		Scribe_Values.LookValue(ref type, "type", GameEventType.Good);
		Scribe_Values.LookValue(ref debugText, "additionalInfo");
	}
}
