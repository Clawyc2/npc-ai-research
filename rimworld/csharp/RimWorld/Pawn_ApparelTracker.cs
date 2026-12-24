using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Pawn_ApparelTracker : Saveable
{
	public const float minMoveSpeedMultiplier = 0.05f;

	public const int maxTicksPerMove = 450;

	public Pawn pawn;

	private List<Apparel> wornApparel = new List<Apparel>();

	public IEnumerable<Thing> WornApparel
	{
		get
		{
			for (int i = 0; i < wornApparel.Count; i++)
			{
				yield return wornApparel[i];
			}
		}
	}

	public IEnumerable<Apparel> WornApparelInOrder
	{
		get
		{
			for (int i = 0; i < wornApparel.Count; i++)
			{
				yield return wornApparel[i];
			}
		}
	}

	public int WornApparelCount => wornApparel.Count;

	public float DamageAbsorption
	{
		get
		{
			float num = 0f;
			int i;
			for (i = 0; i < wornApparel.Count; i++)
			{
				if (!wornApparel[i].def.apparel.damageAbsorption.Any())
				{
					continue;
				}
				float num2 = wornApparel[i].def.apparel.damageAbsorption.Average((DamageAbsorption x) => x.absorption);
				IEnumerable<BodyDefPart> source = from x in pawn.RaceProps.body.GetParts()
					where x.groups.Any((string y) => wornApparel[i].def.apparel.bodyPartGroups.Contains(y))
					select x;
				foreach (BodyDefPart item in source.Distinct())
				{
					num += num2 * item.absoluteFleshCoverage;
				}
			}
			return Mathf.Clamp(num, 0f, 1f);
		}
	}

	public float MoveSpeedMultiplier
	{
		get
		{
			float num = 1f;
			for (int i = 0; i < wornApparel.Count; i++)
			{
				num += wornApparel[i].def.apparel.moveSpeed;
			}
			if (num < 0.05f)
			{
				num = 0.05f;
			}
			return num;
		}
	}

	public bool PsychologicallyNude
	{
		get
		{
			bool flag = false;
			for (int i = 0; i < wornApparel.Count; i++)
			{
				Apparel apparel = wornApparel[i];
				for (int j = 0; j < apparel.def.apparel.bodyPartGroups.Count; j++)
				{
					if (apparel.def.apparel.bodyPartGroups[j] == "Torso")
					{
						flag = true;
					}
					if (flag)
					{
						return false;
					}
				}
			}
			return true;
		}
	}

	public Pawn_ApparelTracker(Pawn pawn)
	{
		this.pawn = pawn;
	}

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref wornApparel, "wornApparel", LookMode.Deep);
		if (Scribe.mode == LoadSaveMode.LoadingVars)
		{
			EnsureWornApparelOrder();
		}
	}

	public float GetDamageAbsorption(BodyDefPart part, InjuryDef injury)
	{
		if (part == null)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < wornApparel.Count; i++)
		{
			for (int j = 0; j < part.groups.Count; j++)
			{
				if (wornApparel[i].def.apparel.bodyPartGroups.Contains(part.groups[j]))
				{
					num += wornApparel[i].def.apparel.damageAbsorption.Where((DamageAbsorption x) => x.injuryDef == injury).Sum((DamageAbsorption x) => x.absorption);
					break;
				}
			}
		}
		return Mathf.Clamp(num, 0f, 1f);
	}

	public bool HasAnything()
	{
		return wornApparel.Any();
	}

	public void SetApparel(Apparel newApparel)
	{
		SlotGroupUtility.Notify_TakingThing(newApparel);
		if (newApparel.SpawnedInWorld)
		{
			newApparel.DeSpawn();
		}
		foreach (ApparelLayer layer in newApparel.def.apparel.layers)
		{
			TryDropApparel(layer, pawn.Position, forbid: false);
		}
		wornApparel.Add(newApparel);
		EnsureWornApparelOrder();
		pawn.drawer.renderer.graphics.ResolveApparelGraphics();
	}

	public bool TryDropApparel(ApparelLayer layer, IntVec3 pos, bool forbid = true)
	{
		for (int i = 0; i < wornApparel.Count; i++)
		{
			Apparel resultingAp;
			if (wornApparel[i].def.apparel.layers.Contains(layer))
			{
				return TryDropApparel(wornApparel[i], out resultingAp, pos, forbid);
			}
		}
		return false;
	}

	public bool TryDropApparel(Apparel ap, out Apparel resultingAp, IntVec3 pos, bool forbid = true)
	{
		if (!wornApparel.Contains(ap))
		{
			Log.Warning(pawn.Label + " tried to drop apparel he didn't have: " + ap.Label);
			resultingAp = null;
			return false;
		}
		wornApparel.Remove(ap);
		Thing resultingThing = null;
		bool result = GenThing.TryDropAndSetForbidden(ap, pos, ThingPlaceMode.Near, out resultingThing, forbid);
		resultingAp = resultingThing as Apparel;
		pawn.drawer.renderer.graphics.ResolveApparelGraphics();
		return result;
	}

	public void DropAllApparel(IntVec3 pos, bool forbid = true)
	{
		while (wornApparel.Any())
		{
			TryDropApparel(wornApparel.First(), out var _, pos, forbid);
		}
	}

	private void EnsureWornApparelOrder()
	{
		wornApparel.Sort((Apparel a, Apparel b) => a.def.apparel.Layer.CompareTo(b.def.apparel.Layer));
	}
}
