using System.Collections.Generic;

namespace Verse;

public class DesignationManager : Saveable
{
	public List<Designation> allDesignations = new List<Designation>();

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref allDesignations, "allDesignations", LookMode.Deep);
	}

	public void DrawDesignations()
	{
		for (int i = 0; i < allDesignations.Count; i++)
		{
			allDesignations[i].DesignationDraw();
		}
	}

	public void AddDesignation(Designation newDes)
	{
		if (newDes.def.targetType == TargetType.Cell && DesignationAt(newDes.target.Loc, newDes.def) != null)
		{
			Log.Message("Tried to double-add designation at location " + newDes.target);
		}
		else if (newDes.def.targetType == TargetType.Thing && DesignationOn(newDes.target.Thing, newDes.def) != null)
		{
			Log.Message("Tried to double-add designation on Thing " + newDes.target);
		}
		else
		{
			allDesignations.Add(newDes);
		}
	}

	public Designation DesignationOn(Thing t, DesignationDef def)
	{
		if (def.targetType == TargetType.Cell)
		{
			Log.Error("Designations of type " + def.defName + " are indexed by location only and you are trying to get one on a Thing.");
			return null;
		}
		foreach (Designation allDesignation in allDesignations)
		{
			if (allDesignation.target.Thing == t && allDesignation.def == def)
			{
				return allDesignation;
			}
		}
		return null;
	}

	public Designation DesignationAt(IntVec3 sq, DesignationDef def)
	{
		if (def.targetType == TargetType.Thing)
		{
			Log.Error("Designations of type " + def.defName + " are indexed by Thing only and you are trying to get one on a location.");
			return null;
		}
		foreach (Designation allDesignation in allDesignations)
		{
			if (allDesignation.target.Loc == sq && allDesignation.def == def)
			{
				return allDesignation;
			}
		}
		return null;
	}

	public IEnumerable<Designation> AllDesignationsOn(Thing t)
	{
		int count = allDesignations.Count;
		for (int i = 0; i < count; i++)
		{
			if (allDesignations[i].target.Thing == t)
			{
				yield return allDesignations[i];
			}
		}
	}

	public IEnumerable<Designation> AllDesignationsAt(IntVec3 c)
	{
		int count = allDesignations.Count;
		for (int i = 0; i < count; i++)
		{
			if (allDesignations[i].target.Loc == c)
			{
				yield return allDesignations[i];
			}
		}
	}

	public IEnumerable<Designation> DesignationsOfDef(DesignationDef def)
	{
		int count = allDesignations.Count;
		for (int i = 0; i < count; i++)
		{
			if (allDesignations[i].def == def)
			{
				yield return allDesignations[i];
			}
		}
	}

	public void RemoveDesignation(Designation des)
	{
		allDesignations.Remove(des);
	}

	public void RemoveAllDesignationsOn(Thing t)
	{
		allDesignations.RemoveAll((Designation d) => d.target.Thing == t);
	}

	public void RemoveAllDesignationsAt(IntVec3 loc)
	{
		allDesignations.RemoveAll((Designation d) => d.target.Loc == loc);
	}
}
