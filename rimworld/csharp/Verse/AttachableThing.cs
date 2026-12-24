using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public abstract class AttachableThing : Thing
{
	public Thing parent;

	public override Vector3 DrawPos
	{
		get
		{
			if (parent != null)
			{
				return parent.DrawPos + Vector3.up * 0.1f;
			}
			return base.DrawPos;
		}
	}

	public abstract string InfoStringAddon { get; }

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_References.LookReference(ref parent, "parent");
		if (Scribe.mode == LoadSaveMode.PostLoadInit && parent != null)
		{
			AttachTo(parent);
		}
	}

	public void AttachTo(Thing parent)
	{
		this.parent = parent;
		if (parent.attachments == null)
		{
			parent.attachments = new List<AttachableThing>();
		}
		parent.attachments.Add(this);
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		base.Destroy(mode);
		if (parent != null)
		{
			parent.attachments.Remove(this);
		}
	}
}
