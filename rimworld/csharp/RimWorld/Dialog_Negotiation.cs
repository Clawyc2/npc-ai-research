using UnityEngine;
using Verse;

namespace RimWorld;

public class Dialog_Negotiation : Dialog_NodeTree
{
	protected Pawn negotiator;

	protected ICommunicable commTarget;

	public Dialog_Negotiation(Pawn negotiator, ICommunicable commTarget, DiaNode startNode)
		: base(startNode)
	{
		this.negotiator = negotiator;
		this.commTarget = commTarget;
		SetCentered(600f, 500f);
	}

	protected override void FillWindow(Rect inRect)
	{
		Rect position = new Rect(0f, 0f, inRect.width, 100f);
		GUI.BeginGroup(position);
		Rect rect = new Rect(0f, 0f, position.width / 2f, 35f);
		Rect rect2 = new Rect(position.width / 2f, 0f, position.width / 2f, 35f);
		Text.Font = GameFont.Medium;
		Widgets.Label(rect, negotiator.Label);
		Text.Alignment = TextAnchor.UpperRight;
		Widgets.Label(rect2, commTarget.GetLabel());
		Text.Alignment = TextAnchor.UpperLeft;
		Rect rect3 = new Rect(0f, rect.yMax, rect.width, 999f);
		Rect rect4 = new Rect(position.width / 2f, rect.yMax, rect.width, 999f);
		Text.Font = GameFont.Small;
		GUI.color = new Color(1f, 1f, 1f, 0.7f);
		Widgets.Label(rect3, "SocialSkillIs".Translate(negotiator.skills.GetSkill(SkillDefOf.Social).level));
		Text.Alignment = TextAnchor.UpperRight;
		Widgets.Label(rect4, commTarget.GetInfoText());
		Text.Alignment = TextAnchor.UpperLeft;
		GUI.color = Color.white;
		GUI.EndGroup();
		Rect drawRect = new Rect(0f, 100f, inRect.width, inRect.height - 100f);
		DrawNode(drawRect);
	}
}
