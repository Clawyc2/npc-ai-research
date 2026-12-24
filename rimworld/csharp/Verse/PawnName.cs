namespace Verse;

public class PawnName
{
	public string first;

	public string last;

	public string nick;

	public bool Valid => first.Length > 0 && last.Length > 0 && nick.Length > 0;

	public bool UsedThisGame
	{
		get
		{
			foreach (PawnName item in ListerPawnNames.AllPawnsNamesEverUsed)
			{
				if (item.SameAs(this))
				{
					return true;
				}
			}
			return false;
		}
	}

	public static PawnName FromString(string rawName)
	{
		string[] array = rawName.Split(' ');
		PawnName pawnName = new PawnName();
		pawnName.first = array[0];
		if (array.Length >= 2)
		{
			pawnName.last = array[1];
		}
		pawnName.ResolveMissingPieces();
		return pawnName;
	}

	public void ResolveMissingPieces()
	{
		if (first.NullOrEmpty())
		{
			Log.Error("No first name!");
			first = "Errorname";
		}
		if (last == null)
		{
			last = string.Empty;
		}
		if (!nick.NullOrEmpty())
		{
			return;
		}
		if (last == string.Empty)
		{
			nick = first;
			return;
		}
		if (Rand.Value < 0.5f)
		{
			nick = first;
		}
		else
		{
			nick = last;
		}
		nick = char.ToUpper(nick[0]) + nick.Substring(1);
	}

	public override string ToString()
	{
		if (nick != first && nick != last)
		{
			return first + " '" + nick + "' " + last;
		}
		return first + " " + last;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!(obj is PawnName pawnName))
		{
			return false;
		}
		return first.Equals(pawnName.first) && last.Equals(pawnName.last) && nick.Equals(pawnName.nick);
	}

	public bool SameAs(PawnName other)
	{
		return first == other.first && last == other.last;
	}

	public override int GetHashCode()
	{
		return first.GetHashCode() ^ last.GetHashCode() ^ nick.GetHashCode();
	}
}
