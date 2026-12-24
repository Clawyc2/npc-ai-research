using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse.Sound;

namespace Verse;

public class LetterStack : Saveable
{
	private const float LettersBottomY = 350f;

	public const float LetterSpacing = 12f;

	private List<Letter> letters = new List<Letter>();

	private float lastTopYInt;

	public float LastTopY => lastTopYInt;

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref letters, "letters", LookMode.Deep);
	}

	public void ReceiveLetter(Letter let)
	{
		SoundDef soundDef = ((let.GameEventType != GameEventType.BadUrgent) ? SoundDef.Named("LetterArrive") : SoundDef.Named("LetterArriveBadUrgent"));
		soundDef.PlayOneShotOnCamera();
		letters.Add(let);
		let.arrivalTime = Time.time;
	}

	public void RemoveLetter(Letter let)
	{
		letters.Remove(let);
	}

	public void LettersOnGUI(float baseY)
	{
		float num = baseY - 30f;
		for (int num2 = letters.Count - 1; num2 >= 0; num2--)
		{
			letters[num2].DrawButtonAt(num);
			num -= 42f;
		}
		lastTopYInt = num;
	}

	public void LettersUpdate()
	{
		letters.RemoveAll((Letter l) => !l.Valid);
	}
}
