using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Verse;

public static class DeepProfiler
{
	private struct Watcher
	{
		public Stopwatch watch;

		public string text;

		public Watcher(string text)
		{
			watch = Stopwatch.StartNew();
			this.text = text;
		}
	}

	private const int MaxDepth = 50;

	private static Stack<Watcher> watchers;

	private static readonly string[] Prefixes;

	static DeepProfiler()
	{
		watchers = new Stack<Watcher>();
		Prefixes = new string[50];
		for (int i = 0; i < 50; i++)
		{
			Prefixes[i] = string.Empty;
			for (int j = 0; j < i; j++)
			{
				Prefixes[i] += "-";
			}
		}
	}

	public static void Start(string text = null)
	{
		if (Prefs.LogDeepProfileData)
		{
			watchers.Push(new Watcher(text));
		}
	}

	public static void End(string text = null)
	{
		if (!Prefs.LogDeepProfileData)
		{
			return;
		}
		if (watchers.Count == 0)
		{
			Log.Error("Ended deep profiling while not profiling.");
			return;
		}
		Watcher watcher = watchers.Pop();
		string text2 = ((text == null) ? watcher.text : text);
		if (text2.NullOrEmpty())
		{
			throw new InvalidOperationException("Deep profiler ran without text in Start or End.");
		}
		Log.Message(Prefixes[watchers.Count] + " " + watcher.watch.ElapsedMilliseconds + "ms " + text2);
	}
}
