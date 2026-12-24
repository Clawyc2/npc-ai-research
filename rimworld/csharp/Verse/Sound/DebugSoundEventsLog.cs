using System.Linq;
using System.Text;

namespace Verse.Sound;

public static class DebugSoundEventsLog
{
	private static LogMessageQueue queue = new LogMessageQueue();

	public static string EventsListingDebugString
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (LogMessage item in queue.Messages.Reverse())
			{
				stringBuilder.AppendLine(item.ToString());
			}
			return stringBuilder.ToString();
		}
	}

	public static void Notify_SoundEvent(SoundDef def, SoundInfo info)
	{
		if (DebugDrawSettings.writeSoundEventsRecord)
		{
			string text = ((!def.isUndefined) ? ((!def.sustain) ? "OneShot: " : "SustainerSpawn: ") : "Undefined: ");
			string text2 = ((def == null) ? "null" : def.defName);
			string str = text + text2 + " - " + info.ToString();
			CreateRecord(str);
		}
	}

	public static void Notify_SustainerEnded(Sustainer sustainer, SoundInfo info)
	{
		string str = "SustainerEnd: " + sustainer.def.defName + " - " + info.ToString();
		CreateRecord(str);
	}

	private static void CreateRecord(string str)
	{
		queue.Enqueue(new LogMessage(str));
	}
}
