using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class PawnBio
{
	public GenderPossibility gender;

	public PawnName name;

	public Backstory childhood;

	public Backstory adulthood;

	public bool pirateKing;

	public Gender ResolveGender()
	{
		if (gender == GenderPossibility.Male)
		{
			return Gender.Male;
		}
		if (gender == GenderPossibility.Female)
		{
			return Gender.Female;
		}
		if (Rand.Value < 0.5f)
		{
			return Gender.Male;
		}
		return Gender.Female;
	}

	public void PostLoad()
	{
		if (childhood != null)
		{
			childhood.PostLoad();
		}
		if (adulthood != null)
		{
			adulthood.PostLoad();
		}
	}

	public void ResolveReferences()
	{
		if (childhood != null)
		{
			childhood.ResolveReferences();
		}
		if (adulthood != null)
		{
			adulthood.ResolveReferences();
		}
	}

	public IEnumerable<string> ConfigErrors()
	{
		if (childhood != null)
		{
			foreach (string item in childhood.ConfigErrors())
			{
				yield return item;
			}
		}
		if (adulthood == null)
		{
			yield break;
		}
		foreach (string item2 in adulthood.ConfigErrors())
		{
			yield return item2;
		}
	}

	public override string ToString()
	{
		return string.Concat("PawnBio(", name, ")");
	}
}
