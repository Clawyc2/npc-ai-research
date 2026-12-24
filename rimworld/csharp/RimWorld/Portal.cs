using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld;

public class Portal : ThingWithComponents
{
	protected class QueuedPawn
	{
		public Pawn pawn;

		public int SpawnDelay;

		public QueuedPawn(Pawn newQueuedPawn, int newSpawnDelay)
		{
			pawn = newQueuedPawn;
			SpawnDelay = newSpawnDelay;
		}

		public void SpawnFrom(IntVec3 Loc)
		{
			GenSpawn.Spawn(pawn, Loc, IntRot.north);
		}
	}

	protected const float GraphicRotationPerTick = 1f;

	protected const int ScanRadius = 1;

	protected const int TicksBetweenScans = 50;

	protected const int MinSpewDelay = 50;

	protected const int MaxSpewDelay = 50;

	protected int TicksUntilNextSpew;

	protected List<QueuedPawn> PawnQueue = new List<QueuedPawn>();

	protected bool Spewing;

	protected int TicksUntilNextScan;

	protected float CurGraphicRotation;

	protected readonly Material ScanRadiusMat = MaterialPool.MatFrom("Things/Special/PortalScanRad");

	public Portal()
	{
		GenerateNewPawnQueue();
		TicksUntilNextScan = Rand.Range(0, 51);
	}

	public override void SpawnSetup()
	{
		base.SpawnSetup();
	}

	public void UsedByForOneTick(Pawn p)
	{
	}

	public void UseEndingBy(Pawn p)
	{
	}

	public void StartSpewCountDown()
	{
		if (!CountingDownToSpew())
		{
			TicksUntilNextSpew = Rand.RangeInclusive(50, 50);
		}
	}

	private void ScanForDisturbances()
	{
		if (CountingDownToSpew())
		{
			return;
		}
		int num = GenRadial.NumCellsToFillForRadius_ManualRadialPattern(1);
		for (int i = 0; i < num; i++)
		{
			IntVec3 c = base.Position + GenRadial.ManualRadialPattern[i];
			foreach (Thing item in Find.ThingGrid.ThingsAt(c))
			{
				if (item.def.category == EntityCategory.Pawn)
				{
					StartSpewCountDown();
				}
			}
		}
	}

	private bool CountingDownToSpew()
	{
		return TicksUntilNextSpew > 0;
	}

	public override void Tick()
	{
		if (!CountingDownToSpew())
		{
			TicksUntilNextScan--;
			if (TicksUntilNextScan <= 0)
			{
				ScanForDisturbances();
				TicksUntilNextScan = 50;
			}
		}
		if (Spewing)
		{
			List<QueuedPawn> list = new List<QueuedPawn>();
			foreach (QueuedPawn item in PawnQueue)
			{
				item.SpawnDelay--;
				if (item.SpawnDelay <= 0)
				{
					item.SpawnFrom(base.Position);
					list.Add(item);
				}
			}
			foreach (QueuedPawn item2 in list)
			{
				PawnQueue.Remove(item2);
			}
			if (PawnQueue.Count == 0)
			{
				FinishedSpewing();
			}
		}
		if (TicksUntilNextSpew > 0)
		{
			TicksUntilNextSpew--;
			if (TicksUntilNextSpew <= 0)
			{
				BeginSpew();
			}
		}
		CurGraphicRotation += 1f;
	}

	private void BeginSpew()
	{
		Spewing = true;
	}

	private void FinishedSpewing()
	{
		Destroy();
	}

	private void GenerateNewPawnQueue()
	{
		PawnQueue.Clear();
		int num = Rand.RangeInclusive(1, 6);
		for (int i = 0; i < num; i++)
		{
			QueueSingleEnemy(i * 200);
		}
	}

	private void QueueSingleEnemy(int newDelay)
	{
		Faction faction = Find.FactionManager.AllFactions.Where((Faction fac) => fac.IsHostileToward(Faction.OfColony)).RandomElement();
		Pawn newQueuedPawn = PawnGenerator.GeneratePawn("Scavenger", faction);
		QueuedPawn item = new QueuedPawn(newQueuedPawn, newDelay);
		PawnQueue.Add(item);
	}

	public override void Draw()
	{
		if (!CountingDownToSpew() && !Spewing)
		{
			Graphics.DrawMesh(MeshPool.plane30, base.Position.ToVector3ShiftedWithAltitude(def.altitude - 0.05f), Quaternion.identity, ScanRadiusMat, 0);
		}
		Graphics.DrawMesh(MeshPool.plane10, base.Position.ToVector3ShiftedWithAltitude(def.altitude), Quaternion.AngleAxis(CurGraphicRotation, Vector3.up), def.drawMat, 0);
	}
}
