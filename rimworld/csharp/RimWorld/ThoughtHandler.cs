using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public class ThoughtHandler : Saveable
{
	public Pawn pawn;

	private List<Thought> thoughts = new List<Thought>();

	private HashSet<ThoughtDef> fastDistinctThoughtDefs = new HashSet<ThoughtDef>();

	public IEnumerable<ThoughtDef> DistinctThoughtDefs => fastDistinctThoughtDefs;

	public ThoughtHandler(Pawn pawn)
	{
		this.pawn = pawn;
	}

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref thoughts, "thoughts", LookMode.Deep);
		if (Scribe.mode != LoadSaveMode.LoadingVars)
		{
			return;
		}
		fastDistinctThoughtDefs.Clear();
		foreach (Thought thought in thoughts)
		{
			if (!fastDistinctThoughtDefs.Contains(thought.def))
			{
				fastDistinctThoughtDefs.Add(thought.def);
			}
		}
	}

	public IEnumerable<Thought> ThoughtsOfDef(ThoughtDef def)
	{
		return thoughts.Where((Thought tho) => tho.def == def);
	}

	public void ThoughtInterval()
	{
		for (int i = 0; i < thoughts.Count; i++)
		{
			thoughts[i].ThoughtInterval();
		}
		for (int num = thoughts.Count - 1; num >= 0; num--)
		{
			Thought th = thoughts[num];
			if (th.Expired)
			{
				thoughts.Remove(th);
				if (!thoughts.Where((Thought otherThought) => otherThought.def == th.def && !otherThought.Expired).Any())
				{
					fastDistinctThoughtDefs.Remove(th.def);
				}
				if (th.def.nextThought != null)
				{
					TryGainThought(th.def.nextThought);
				}
			}
		}
		List<ThoughtDef> allDefsListForReading = DefDatabase<ThoughtDef>.AllDefsListForReading;
		int count = allDefsListForReading.Count;
		for (int j = 0; j < count; j++)
		{
			if (allDefsListForReading[j].activePredicate != null && allDefsListForReading[j].activePredicate(pawn))
			{
				TryGainThought(allDefsListForReading[j]);
			}
		}
		for (int k = 0; k < pawn.story.traits.allTraits.Count; k++)
		{
			TraitDegreeData dataAtDegree = pawn.story.traits.allTraits[k].DataAtDegree;
			if (dataAtDegree.permaThought != null)
			{
				TryGainThought(dataAtDegree.permaThought);
			}
		}
	}

	public float EffectOfThoughtGroup(ThoughtDef groupDef, ThoughtEffectType effectType)
	{
		float num = 0f;
		float num2 = 1f;
		float num3 = 0f;
		int num4 = 0;
		for (int i = 0; i < thoughts.Count; i++)
		{
			Thought thought = thoughts[i];
			if (thought.def == groupDef)
			{
				if (num4 < groupDef.stackLimit)
				{
					float num5 = thought.BaseEffectOn(effectType) * num2;
					num += num5;
					num2 *= thought.def.stackedEffectMultiplier;
				}
				num3 += thought.TotalEffectMultiplier(pawn);
				num4++;
			}
		}
		float num6 = num3 / (float)num4;
		return num * num6;
	}

	public void TryGainThought(ThoughtDef def)
	{
		TryGainThought(new Thought(def));
	}

	public void TryGainThought(Thought newThought)
	{
		if (newThought == null)
		{
			Log.Warning(string.Concat(pawn, " tried to gain null thought."));
		}
		else
		{
			if (pawn.MindState.Sanity != 0 && !newThought.def.validWhileBroken)
			{
				return;
			}
			if (newThought.def.nullifyingTraits != null)
			{
				for (int i = 0; i < newThought.def.nullifyingTraits.Count; i++)
				{
					if (pawn.story.traits.HasTrait(newThought.def.nullifyingTraits[i]))
					{
						return;
					}
				}
			}
			if (newThought.def.requiredTraits != null)
			{
				for (int j = 0; j < newThought.def.requiredTraits.Count; j++)
				{
					if (!pawn.story.traits.HasTrait(newThought.def.requiredTraits[j]))
					{
						return;
					}
				}
			}
			if (!fastDistinctThoughtDefs.Contains(newThought.def))
			{
				fastDistinctThoughtDefs.Add(newThought.def);
			}
			Thought_Observation newThoughtObs = newThought as Thought_Observation;
			if (newThoughtObs != null)
			{
				Thought_Observation thought_Observation = (Thought_Observation)thoughts.Where((Thought th) => th.def == newThought.def && th is Thought_Observation && (th as Thought_Observation).targetHash == newThoughtObs.targetHash).MaxBy((Thought th) => th.age);
				if (thought_Observation != null)
				{
					thought_Observation.Renew();
				}
				else
				{
					thoughts.Add(newThought);
				}
				return;
			}
			int num = thoughts.Where((Thought th) => th.def == newThought.def).Count();
			if (num < newThought.def.stackLimit)
			{
				thoughts.Add(newThought);
				return;
			}
			thoughts.Where((Thought th) => th.def == newThought.def).MaxBy((Thought th) => -th.age)?.Renew();
		}
	}

	internal void Notify_SanityStateChanged()
	{
		thoughts.Clear();
		fastDistinctThoughtDefs.Clear();
	}
}
