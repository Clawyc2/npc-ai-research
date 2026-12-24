namespace Verse;

public class LoadableXmlAsset
{
	public string name;

	public string contents;

	public LoadableXmlAsset(string name, string contents)
	{
		this.name = name;
		this.contents = contents;
	}

	public override string ToString()
	{
		return name;
	}
}
