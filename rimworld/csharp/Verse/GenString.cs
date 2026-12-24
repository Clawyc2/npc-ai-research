namespace Verse;

public static class GenString
{
	private static string[] numberStrings;

	static GenString()
	{
		numberStrings = new string[10000];
		for (int i = 0; i < 10000; i++)
		{
			numberStrings[i] = (i - 5000).ToString();
		}
	}

	public static string NumberString(int num)
	{
		if (num < -4999)
		{
			return num.ToString();
		}
		if (num > 4999)
		{
			return num.ToString();
		}
		return numberStrings[num + 5000];
	}
}
