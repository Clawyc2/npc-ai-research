using Verse;

namespace RimWorld;

public static class SlotGroupUtility
{
	public static void Notify_TakingThing(Thing t)
	{
		if (t.SpawnedInWorld)
		{
			SlotGroup slotGroup = t.Position.GetSlotGroup();
			if (slotGroup != null && slotGroup.parent != null)
			{
				slotGroup.parent.Notify_LostThing(t);
			}
		}
	}
}
