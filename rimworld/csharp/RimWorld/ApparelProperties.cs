using System.Collections.Generic;
using System.Linq;

namespace RimWorld;

public class ApparelProperties
{
	public List<DamageAbsorption> damageAbsorption = new List<DamageAbsorption>();

	public float moveSpeed;

	public string graphicPath = string.Empty;

	public List<ApparelLayer> layers = new List<ApparelLayer>();

	public float commonality = 100f;

	public List<string> tags = new List<string>();

	public List<string> bodyPartGroups = new List<string>();

	public ApparelLayer Layer => layers.LastOrDefault();

	public ApparelProperties()
	{
		layers.Add(ApparelLayer.OnSkin);
	}
}
