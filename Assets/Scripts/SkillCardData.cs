// <summary>
// 스킬카드의 효과를 정의하는 DB
// </summary>

using UnityEngine;

[CreateAssetMenu(
    fileName = "SkillCard",
    menuName = "Cards/Skill Card")]
public class SkillCardData : CardData
{
    public SkillCardType effectType;

    public int value;

    /// <summary>Apply this skill to a unit on the battlefield.</summary>
    /// <returns>True when the effect was applied to a valid target.</returns>
    public bool ApplyEffect(BattleUnitState target)
    {
        if (target == null)
        {
            Debug.LogWarning($"{cardName}: 효과를 적용할 유닛이 없습니다.");
            return false;
        }

        switch (effectType)
        {
            case SkillCardType.BuffAttack: //분노 카드
                target.AddTemporaryAttack(value);
                return true;

            case SkillCardType.Heal: //회복약 카드
                target.Heal(value);
                return true;

            default:
                Debug.LogWarning($"{cardName}: 아직 구현되지 않은 효과입니다 ({effectType}).");
                return false;
        }
    }
}
