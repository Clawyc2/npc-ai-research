using System.Collections.Generic;
using UnityEngine;

namespace Verse.Noise;

public static class NoiseDebugUI
{
	private class NoiseRender
	{
		public Texture2D tex;

		public string name;

		public NoiseRender(Texture2D tex, string name)
		{
			this.tex = tex;
			this.name = name;
		}
	}

	private static List<NoiseRender> storedRenders = new List<NoiseRender>();

	public static IntVec2 RenderSize
	{
		set
		{
			NoiseRenderer.renderSize = value;
		}
	}

	public static void StoreNoiseRender(ModuleBase noise, string name, IntVec2 renderSize)
	{
		RenderSize = renderSize;
		StoreNoiseRender(noise, name);
	}

	public static void StoreNoiseRender(ModuleBase noise, string name)
	{
		if (Prefs.DevMode && DebugDrawSettings.drawRecordedNoise)
		{
			Texture2D tex = NoiseRenderer.NoiseRendered(noise);
			NoiseRender item = new NoiseRender(tex, name);
			storedRenders.Add(item);
		}
	}

	public static void NoiseDebugOnGUI()
	{
		if (!Prefs.DevMode || !DebugDrawSettings.drawRecordedNoise)
		{
			return;
		}
		if (Widgets.TextButton(new Rect(100f, 0f, 200f, 30f), "Clear noise renders"))
		{
			Clear();
		}
		if (Widgets.TextButton(new Rect(300f, 0f, 200f, 30f), "Hide noise renders"))
		{
			DebugDrawSettings.drawRecordedNoise = false;
		}
		float num = 0f;
		float num2 = 50f;
		Text.Font = GameFont.Tiny;
		foreach (NoiseRender storedRender in storedRenders)
		{
			if (num + (float)storedRender.tex.width + 5f > (float)Screen.width)
			{
				num = 0f;
				num2 += (float)(storedRender.tex.height + 5 + 25);
			}
			Rect position = new Rect(num, num2, storedRender.tex.width, storedRender.tex.height);
			GUI.DrawTexture(position, storedRender.tex);
			Rect rect = new Rect(num, num2 - 15f, storedRender.tex.width, storedRender.tex.height);
			Widgets.Label(rect, storedRender.name);
			num += (float)(storedRender.tex.width + 5);
		}
	}

	public static void Clear()
	{
		storedRenders.Clear();
	}
}
