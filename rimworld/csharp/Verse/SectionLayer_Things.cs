using System.Collections.Generic;

namespace Verse;

public abstract class SectionLayer_Things : SectionLayer
{
	protected bool requireAddToMapMesh;

	public SectionLayer_Things(Section section)
		: base(section)
	{
	}

	public override void DrawLayer()
	{
		if (DebugDrawSettings.drawThingsPrinted)
		{
			base.DrawLayer();
		}
	}

	public override void Regenerate()
	{
		ClearSubMeshes(MeshParts.All);
		foreach (IntVec3 item in section.MapRect)
		{
			List<Thing> list = Find.ThingGrid.ThingsListAt(item);
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				Thing thing = list[i];
				if ((thing.def.drawerType != 0 || !requireAddToMapMesh) && thing.Position.x == item.x && thing.Position.z == item.z)
				{
					TakePrintFrom(thing);
				}
			}
		}
		CookAllNonEmpty(MeshParts.All);
	}

	protected abstract void TakePrintFrom(Thing t);
}
