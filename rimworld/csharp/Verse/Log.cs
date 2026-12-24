using System;
using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public static class Log
{
	private static LogMessageQueue messageQueue = new LogMessageQueue();

	public static IEnumerable<LogMessage> Messages => messageQueue.Messages;

	public static void Message(string text)
	{
		Debug.Log(text);
		messageQueue.Enqueue(new LogMessage(LogMessageType.Message, text, StackTraceUtility.ExtractStackTrace()));
	}

	public static void Warning(string text)
	{
		Debug.LogWarning(text);
		messageQueue.Enqueue(new LogMessage(LogMessageType.Warning, text, StackTraceUtility.ExtractStackTrace()));
	}

	public static void Error(string text)
	{
		Debug.LogError(text);
		messageQueue.Enqueue(new LogMessage(LogMessageType.Error, text, StackTraceUtility.ExtractStackTrace()));
		if (Prefs.DevMode || Time.timeSinceLevelLoad < 1f)
		{
			LogPane.Open();
		}
	}

	public static void Notify_Exception(Exception e)
	{
		messageQueue.Enqueue(new LogMessage(LogMessageType.Error, e.Message, e.StackTrace));
		if (Time.timeSinceLevelLoad < 1f)
		{
			LogPane.Open();
		}
	}

	internal static void Clear()
	{
		messageQueue.Clear();
	}
}
