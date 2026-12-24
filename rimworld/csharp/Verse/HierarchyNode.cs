namespace Verse;

public class HierarchyNode
{
	public int nestLevel;

	public bool isOpen;

	public virtual bool Openable => true;
}
