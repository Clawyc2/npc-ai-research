using System;
using System.Text;

namespace Verse;

public static class Translator
{
	public static string Translate(this string key)
	{
		if (key == null || key == string.Empty)
		{
			return key;
		}
		if (LanguageDatabase.activeLanguage == null)
		{
			Log.Error("No active language! Cannot translate from key " + key + ".");
			return key;
		}
		if (!LanguageDatabase.activeLanguage.TryGetTextFromKey(key, out var translated))
		{
			LanguageDatabase.defaultLanguage.TryGetTextFromKey(key, out translated);
			if (Prefs.DevMode)
			{
				return PseudoTranslated(translated);
			}
		}
		return translated;
	}

	public static string Translate(this string key, params object[] args)
	{
		if (key == null || key == string.Empty)
		{
			return key;
		}
		if (LanguageDatabase.activeLanguage == null)
		{
			Log.Error("No active language! Cannot translate from key " + key + ".");
			return key;
		}
		if (!LanguageDatabase.activeLanguage.TryGetTextFromKey(key, out var translated))
		{
			LanguageDatabase.defaultLanguage.TryGetTextFromKey(key, out translated);
			if (Prefs.DevMode)
			{
				translated = PseudoTranslated(translated);
			}
		}
		string result = translated;
		try
		{
			result = string.Format(translated, args);
		}
		catch (Exception ex)
		{
			Log.Error("Exception translating '" + translated + "': " + ex.ToString());
		}
		return result;
	}

	public static string TranslateMaybe(this string key)
	{
		if (key == null || key.Length < 2)
		{
			return key;
		}
		if (key[0] != '[' || key[key.Length - 1] != ']')
		{
			return key;
		}
		return key.Substring(1, key.Length - 2).Translate();
	}

	private static string PseudoTranslated(string original)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in original)
		{
			string text = "*";
			stringBuilder.Append(c switch
			{
				'a' => "à", 
				'b' => "þ", 
				'c' => "ç", 
				'd' => "ð", 
				'e' => "è", 
				'f' => "Ƒ", 
				'g' => "ğ", 
				'h' => "ĥ", 
				'i' => "ì", 
				'j' => "ĵ", 
				'k' => "к", 
				'l' => "ſ", 
				'm' => "ṁ", 
				'n' => "ƞ", 
				'o' => "ò", 
				'p' => "ṗ", 
				'q' => "q", 
				'r' => "ṟ", 
				's' => "ș", 
				't' => "ṭ", 
				'u' => "ù", 
				'v' => "ṽ", 
				'w' => "ẅ", 
				'x' => "ẋ", 
				'y' => "ý", 
				'z' => "ž", 
				_ => string.Empty + c, 
			});
		}
		return stringBuilder.ToString();
	}
}
