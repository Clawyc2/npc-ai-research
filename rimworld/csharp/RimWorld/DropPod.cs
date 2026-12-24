using UnityEngine;
using Verse;
using Verse.Sound;
using VerseBase;

namespace RimWorld;

public class DropPod : Thing
{
	public int age;

	public DropPodInfo info;

	private static readonly SoundDef OpenSound = SoundDef.Named("DropPodOpen");

	public override Mesh DrawMesh => MeshPool.plane30Twist;

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref age, "age", 0);
		Scribe_Deep.LookDeep(ref info, "info");
	}

	public override void Tick()
	{
		age++;
		if (age > info.openDelay)
		{
			PodOpen();
		}
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		foreach (Thing containedThing in info.containedThings)
		{
			containedThing.Destroy();
		}
		base.Destroy(mode);
		if (mode == DestroyMode.Kill)
		{
			for (int i = 0; i < 1; i++)
			{
				Thing thing = ThingMaker.MakeThing(ThingDef.Named("ChunkSlag"));
				GenPlace.TryPlaceThing(thing, base.Position, ThingPlaceMode.Near);
			}
		}
	}

	private void PodOpen()
	{
		foreach (Thing containedThing in info.containedThings)
		{
			GenPlace.TryPlaceThing(containedThing, base.Position, ThingPlaceMode.Near);
		}
		info.containedThings.Clear();
		if (info.leaveSlag)
		{
			for (int i = 0; i < 1; i++)
			{
				Thing thing = ThingMaker.MakeThing(ThingDef.Named("ChunkSlag"));
				GenPlace.TryPlaceThing(thing, base.Position, ThingPlaceMode.Near);
			}
		}
		OpenSound.PlayOneShot(base.Position);
		Destroy();
	}
}
