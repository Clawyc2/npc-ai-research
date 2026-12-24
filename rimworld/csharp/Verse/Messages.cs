using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse.Sound;

namespace Verse;

public static class Messages
{
	private class MessageLine
	{
		private const float DefaultMessageLifespan = 10f;

		private const float FadeoutDuration = 0.6f;

		public string text;

		private float startingTime;

		public int startingFrame;

		protected float Age => Time.time - startingTime;

		protected float TimeLeft => 10f - Age;

		public bool Expired => TimeLeft <= 0f;

		public MessageLine(string Text)
		{
			text = Text;
			startingFrame = Time.frameCount;
			startingTime = Time.time;
		}

		public void Draw(int yOffset)
		{
			Vector2 vector = Text.CalcSize(text);
			if (TimeLeft < 0.6f)
			{
				float a = TimeLeft / 0.6f;
				GUI.color = new Color(1f, 1f, 1f, a);
			}
			Rect rect = new Rect(0f, yOffset, vector.x, 27f);
			Widgets.Label(rect, text);
			GUI.color = Color.white;
		}
	}

	private const int MessageYInterval = 32;

	private static List<MessageLine> activeMessages = new List<MessageLine>();

	private static readonly Vector2 MessagesTopLeftStandard = new Vector2(140f, 16f);

	public static void Update()
	{
		activeMessages.RemoveAll((MessageLine message) => message.Expired);
	}

	public static void Message(string MessageText)
	{
		Message(MessageText, MessageSound.Standard);
	}

	public static void Message(string MessageText, MessageSound sound)
	{
		if (MessageText != string.Empty)
		{
			foreach (MessageLine activeMessage in activeMessages)
			{
				if (activeMessage.text == MessageText && activeMessage.startingFrame == Time.frameCount)
				{
					return;
				}
			}
			MessageLine item = new MessageLine(MessageText);
			activeMessages.Add(item);
		}
		if (sound != 0)
		{
			SoundDef soundDef = null;
			if (sound == MessageSound.Standard)
			{
				soundDef = SoundDefOf.MessageAlert;
			}
			if (sound == MessageSound.Reject)
			{
				soundDef = SoundDefOf.ClickReject;
			}
			if (sound == MessageSound.Benefit)
			{
				soundDef = SoundDefOf.MessageBenefit;
			}
			if (sound == MessageSound.Negative)
			{
				soundDef = SoundDefOf.MessageAlertNegative;
			}
			if (sound == MessageSound.SeriousAlert)
			{
				soundDef = SoundDefOf.MessageSeriousAlert;
			}
			soundDef.PlayOneShotOnCamera();
		}
	}

	public static void MessagesDoGUI()
	{
		Text.Font = GameFont.Small;
		Vector2 messagesTopLeftStandard = MessagesTopLeftStandard;
		float x = messagesTopLeftStandard.x;
		Vector2 messagesTopLeftStandard2 = MessagesTopLeftStandard;
		GUI.BeginGroup(new Rect(x, messagesTopLeftStandard2.y, 999f, 999f));
		int num = 0;
		for (int num2 = activeMessages.Count - 1; num2 >= 0; num2--)
		{
			activeMessages[num2].Draw(num);
			num += 32;
		}
		GUI.EndGroup();
	}
}
