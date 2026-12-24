using System.Text;
using Verse;

namespace RimWorld.SquadAI;

public struct TriggerSignal
{
	public TriggerSignalType type;

	public string memo;

	public Pawn pawn;

	public DamageInfo dinfo;

	public PawnLostCondition condition;

	public static TriggerSignal ForTick => new TriggerSignal(TriggerSignalType.Tick);

	public TriggerSignal(TriggerSignalType type)
	{
		this.type = type;
		memo = null;
		pawn = null;
		dinfo = default(DamageInfo);
		condition = PawnLostCondition.Undefined;
	}

	public static TriggerSignal ForMemo(string memo)
	{
		TriggerSignal result = new TriggerSignal(TriggerSignalType.Memo);
		result.memo = memo;
		return result;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("(");
		stringBuilder.Append(type.ToString());
		if (memo != null)
		{
			stringBuilder.Append(", memo=" + memo);
		}
		if (pawn != null)
		{
			stringBuilder.Append(", pawn=" + pawn);
		}
		if (dinfo.Def != null)
		{
			stringBuilder.Append(", dinfo=" + dinfo);
		}
		if (condition != 0)
		{
			stringBuilder.Append(", condition=" + condition);
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}
}
