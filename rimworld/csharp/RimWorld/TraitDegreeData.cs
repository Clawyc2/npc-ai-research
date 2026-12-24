using System.Collections.Generic;

namespace RimWorld;

public class TraitDegreeData
{
	public string label;

	public string description;

	public int degree;

	public List<TraitStatEffect> statEffects;

	public ThoughtDef permaThought;

	private float commonality = -1f;

	public float Commonality
	{
		get
		{
			if (commonality >= 0f)
			{
				return commonality;
			}
			return degree switch
			{
				0 => 1f, 
				1 => 1f, 
				2 => 0.4f, 
				3 => 0.2f, 
				4 => 0.1f, 
				_ => 0.05f, 
			};
		}
	}
}
